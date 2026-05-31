// Quill.js interop for Blazor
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
    }
};
