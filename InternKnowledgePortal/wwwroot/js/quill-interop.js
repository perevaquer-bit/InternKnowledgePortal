// Quill.js interop for Blazor

// Intercept all internal link clicks and strip target="_blank" so Blazor's router handles them client-side
document.addEventListener('click', function (e) {
    const anchor = e.target.closest('a');
    if (anchor && anchor.href && anchor.href.startsWith(window.location.origin)) {
        if (anchor.getAttribute('target') === '_blank') {
            anchor.removeAttribute('target');
        }
    }
}, true);

// Override standard link formatting to support relative links and prepend protocol to protocol-less external links
(function () {
    if (typeof Quill !== 'undefined') {
        const Link = Quill.import('formats/link');
        class CustomLink extends Link {
            static sanitize(url) {
                if (!url) return url;
                // If it starts with relative path indicators, return as-is
                if (url.startsWith('/') || url.startsWith('#') || url.startsWith('./') || url.startsWith('../')) {
                    return url;
                }
                // If it doesn't have a protocol (like ://, mailto:, tel:), prepend http://
                const hasProtocol = url.indexOf('://') > -1 || url.startsWith('mailto:') || url.startsWith('tel:');
                if (!hasProtocol) {
                    return 'http://' + url;
                }
                return super.sanitize(url);
            }
        }
        Quill.register(CustomLink, true);
    }
})();

window.quillInterop = {
    init: function (elementId) {
        const container = document.getElementById(elementId);
        if (!container) return;
        if (container.__quill) return; // Already initialized

        const quill = new Quill('#' + elementId, {
            theme: 'snow',
            placeholder: 'Write your article content here...',
            modules: {
                toolbar: [
                    [{ 'header': [1, 2, 3, false] }],
                    ['bold', 'italic', 'underline', 'strike'],
                    ['blockquote', 'code-block'],
                    [{ 'list': 'ordered' }, { 'list': 'bullet' }],
                    ['link'],
                    ['clean']
                ]
            }
        });
        
        quill.on('selection-change', function (range) {
            if (range) {
                quill.lastSelection = range;
            }
        });

        container.__quill = quill;
    },
    getContent: function (elementId) {
        const container = document.getElementById(elementId);
        if (container && container.__quill) {
            return container.__quill.root.innerHTML;
        }
        return '';
    },
    setContent: function (elementId, html) {
        const container = document.getElementById(elementId);
        if (container && container.__quill) {
            container.__quill.root.innerHTML = html;
        }
    },
    getSelectedText: function (elementId) {
        const container = document.getElementById(elementId);
        if (container && container.__quill) {
            const quill = container.__quill;
            const range = quill.lastSelection || quill.getSelection();
            if (range && range.length > 0) {
                return quill.getText(range.index, range.length);
            }
        }
        return '';
    },
    insertLink: function (elementId, text, url) {
        const container = document.getElementById(elementId);
        if (container && container.__quill) {
            const quill = container.__quill;
            // Restore selection or use getSelection
            let range = quill.lastSelection;
            if (!range) {
                range = quill.getSelection(true);
            }
            if (range) {
                const index = range.index;
                const length = range.length;
                if (length > 0) {
                    // Replace the text with new text and format it as link
                    quill.deleteText(index, length);
                    quill.insertText(index, text, 'link', url);
                    quill.setSelection(index + text.length);
                } else {
                    quill.insertText(index, text, 'link', url);
                    quill.setSelection(index + text.length);
                }
            } else {
                const length = quill.getLength();
                quill.insertText(length - 1, text, 'link', url);
            }
        }
    }
};
