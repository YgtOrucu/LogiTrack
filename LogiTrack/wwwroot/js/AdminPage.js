
const dropZone = document.getElementById('dropZone');
if (dropZone) {
    ['dragenter', 'dragover'].forEach(evt => {
        dropZone.addEventListener(evt, e => {
            e.preventDefault();
            dropZone.style.borderColor = 'var(--color-accent)';
            dropZone.style.background = '#fffbf0';
        });
    });
    ['dragleave', 'drop'].forEach(evt => {
        dropZone.addEventListener(evt, () => {
            dropZone.style.borderColor = '';
            dropZone.style.background = '';
        });
    });

    document.getElementById('csvFile')?.addEventListener('change', function () {
        const name = this.files[0]?.name;
        if (name) {
            const label = dropZone.querySelector('.ct-drop-zone__text strong');
            if (label) label.textContent = name;
        }
    });
}
