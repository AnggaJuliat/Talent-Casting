function updateDate() {
    const now = new Date();

    const optionsDate = {
        year: 'numeric',
        month: 'long',
        day: 'numeric'
    };
    const dateFormatted = now.toLocaleDateString('id-ID', optionsDate);

    const hours = String(now.getHours()).padStart(2, '0');
    const minutes = String(now.getMinutes()).padStart(2, '0');
    const seconds = String(now.getSeconds()).padStart(2, '0');

    const timeFormatted = `${hours}:${minutes}:${seconds}`;

    document.getElementById('waktu').textContent = `${dateFormatted} ${timeFormatted}`;
}

updateDate();

setInterval(updateDate, 1000);
function updateDate() {
    const now = new Date();

    const optionsDate = {
        year: 'numeric',
        month: 'long',
        day: 'numeric'
    };
    const dateFormatted = now.toLocaleDateString('id-ID', optionsDate);

    const hours = String(now.getHours()).padStart(2, '0');
    const minutes = String(now.getMinutes()).padStart(2, '0');
    const seconds = String(now.getSeconds()).padStart(2, '0');

    const timeFormatted = `${hours}:${minutes}:${seconds}`;

    document.getElementById('waktu').textContent = `${dateFormatted} ${timeFormatted}`;
}

updateDate();

setInterval(updateDate, 1000);
