window.smartGrid = {
    setupResizers: function (tableId) {
        const table = document.getElementById(tableId);
        if (!table) return;

        const savedWidths = localStorage.getItem('grid_widths_' + tableId);
        if (savedWidths) {
            const widths = JSON.parse(savedWidths);
            const ths = table.querySelectorAll('th');
            ths.forEach((th, index) => {
                if (widths[index]) th.style.width = widths[index];
            });
        }

        const cols = table.querySelectorAll('th');
        cols.forEach(col => {
            const resizer = col.querySelector('.column-resizer');
            if (!resizer) return;

            let x = 0;
            let w = 0;

            const mouseDownHandler = function (e) {
                document.body.style.userSelect = 'none';
                x = e.clientX;
                const styles = window.getComputedStyle(col);
                w = parseInt(styles.width, 10);

                document.addEventListener('mousemove', mouseMoveHandler);
                document.addEventListener('mouseup', mouseUpHandler);
                resizer.classList.add('resizing');
            };

            const mouseMoveHandler = function (e) {
                const dx = e.clientX - x;
                const newWidth = Math.max(50, w + dx);
                col.style.width = `${newWidth}px`;
            };

            const mouseUpHandler = function () {
                document.body.style.userSelect = '';
                document.removeEventListener('mousemove', mouseMoveHandler);
                document.removeEventListener('mouseup', mouseUpHandler);
                resizer.classList.remove('resizing');

                const widths = {};
                table.querySelectorAll('th').forEach((th, index) => {
                    widths[index] = th.style.width;
                });
                localStorage.setItem('grid_widths_' + tableId, JSON.stringify(widths));
            };

            resizer.addEventListener('mousedown', mouseDownHandler);
        });
    },

    setupColumnDrag: function (tableId, dotNetRef) {
        // No longer needed - drag handled via Blazor native events
    },

    fixDragCursor: function (tableId) {
        const table = document.getElementById(tableId);
        if (!table) return;

        table.querySelectorAll('.drag-handle').forEach(handle => {
            handle.setAttribute('draggable', 'true');
            handle.style.cursor = 'grab';
            handle.style.pointerEvents = 'auto';

            if (!handle._dragFixed) {
                handle._dragFixed = true;

                handle.addEventListener('dragstart', function(e) {
                    e.dataTransfer.effectAllowed = 'move';
                    e.dataTransfer.setData('text/plain', '');
                    this.style.opacity = '0.4';
                }, true);

                handle.addEventListener('dragend', function(e) {
                    this.style.opacity = '';
                }, true);
            }
        });

        table.querySelectorAll('thead th').forEach(th => {
            if (!th._dropFixed) {
                th._dropFixed = true;

                th.addEventListener('dragover', function(e) {
                    e.preventDefault();
                    e.dataTransfer.dropEffect = 'move';
                }, true);

                th.addEventListener('drop', function(e) {
                    e.preventDefault();
                }, true);
            }
        });
    }
};
