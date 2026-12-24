(() => {
    'use strict';

    document.addEventListener('shown.bs.modal', event => {
        event.target.querySelector('[data-bs-dismiss="modal"]')?.focus();
    });

    function focusMain() {
        const target = document.getElementById('main-content') || document.querySelector('h1');
        if (!target) return;
        if (!target.hasAttribute('tabindex')) target.tabIndex = -1;
        target.focus();
    }

    function canFocus(field) {
        return field && !field.matches(':disabled, [type="hidden"]') && field.getClientRects().length > 0;
    }

    function focusError(target) {
        if (!target) return;
        target.focus({ preventScroll: true });
        const reduced = window.matchMedia('(prefers-reduced-motion: reduce)').matches;
        target.scrollIntoView({ block: 'center', behavior: reduced ? 'instant' : 'smooth' });
    }

    document.addEventListener('DOMContentLoaded', () => {
        // Bootstrap removes the alert before dispatching closed.bs.alert.
        document.querySelectorAll('.alert-dismissible').forEach(alert => {
            alert.addEventListener('closed.bs.alert', focusMain);
        });
        for (const form of document.forms) {
            if (form.method === 'post' && !form.hasAttribute('data-no-warn')) watchChanges(form);
        }

        const summary = document.querySelector('.validation-summary-errors');
        const invalid = Array.from(document.querySelectorAll('.input-validation-error')).find(canFocus);
        const linked = summary?.querySelector('a[href^="#"]');
        const field = linked && document.getElementById(linked.hash.slice(1));
        focusError(invalid || (canFocus(field) ? field : summary));

        // Validation scripts load after site.js. triggerHandler does not bubble.
        const $ = window.jQuery;
        if (!$?.validator) return;
        $('form').on('invalid-form.validate', (_, validator) => {
            // Wait for the plugin to render messages and finish its own focus handling.
            requestAnimationFrame(() => {
                focusError(validator.errorList.find(error => canFocus(error.element))?.element);
            });
        });
    });

    const pending = new Map();
    const dirty = new Set();

    function fieldValue(field) {
        return field.type === 'checkbox' || field.type === 'radio' ? field.checked : field.value;
    }

    function watchChanges(form) {
        const fields = form.querySelectorAll('textarea, select, input:not([type="hidden"], [type="submit"], [type="button"], [type="reset"], [type="image"])');
        if (!fields.length) return;

        const rejected = !!form.querySelector('.validation-summary-errors, .input-validation-error');
        const initial = Array.from(fields, field => [field, fieldValue(field)]);
        function update() {
            const changed = rejected || initial.some(([field, value]) =>
                !field.readOnly && !field.matches(':disabled') && fieldValue(field) !== value);
            if (changed) dirty.add(form);
            else dirty.delete(form);
            syncWarning();
        }

        form.addEventListener('input', update);
        form.addEventListener('change', update);
        form.addEventListener('reset', () => requestAnimationFrame(update));
        window.addEventListener('pageshow', update);
        if (rejected) update();
    }

    function warnBeforeLeaving(event) {
        event.preventDefault();
        event.returnValue = true;

        // Only restore submissions that were pending when the dialog opened.
        const submissions = Array.from(pending);
        if (!submissions.length) return;
        const cancel = () => clearTimeout(timer);
        const timer = setTimeout(() => {
            window.removeEventListener('pagehide', cancel);
            for (const [form, restore] of submissions) {
                if (pending.get(form) === restore) restore();
            }
        }, 0);
        window.addEventListener('pagehide', cancel, { once: true });
    }

    function syncWarning() {
        if (Array.from(dirty).some(form => !pending.has(form))) {
            window.addEventListener('beforeunload', warnBeforeLeaving);
        } else {
            window.removeEventListener('beforeunload', warnBeforeLeaving);
        }
    }

    // Form-level validators run before the submit event reaches document.
    document.addEventListener('submit', event => {
        const form = event.target;
        if (form.method !== 'post' || event.defaultPrevented) return;
        if (pending.has(form)) {
            event.preventDefault();
            return;
        }

        const button = event.submitter || form.querySelector('button[type="submit"]:enabled');
        if (!button) return;

        const { width, paddingInline } = button.style;
        const content = Array.from(button.childNodes);
        function restore() {
            clearTimeout(timeout);
            pending.delete(form);
            button.disabled = false;
            button.style.width = width;
            button.style.paddingInline = paddingInline;
            button.replaceChildren(...content);
            syncWarning();
        }

        const timeout = setTimeout(restore, 15000);
        pending.set(form, restore);
        syncWarning();

        button.style.width = button.offsetWidth + 'px';
        button.style.paddingInline = '0';
        button.textContent = button.dataset.pending
            ?? (button.classList.contains('btn-danger') ? 'Deleting…' : 'Saving…');
        button.disabled = true;
    });

    window.addEventListener('pageshow', () => {
        for (const restore of pending.values()) restore();
    });
})();
