const updateModal = document.getElementById('updateModal');
if (updateModal) {
    updateModal.addEventListener('show.bs.modal', function (event) {
        const btn = event.relatedTarget;
        const d = key => btn.getAttribute('data-' + key) ?? '';

        document.getElementById('modalTrackingBadge').textContent = d('tracking');
        document.getElementById('m_Id').value = d('id');

        document.getElementById('m_SenderName').value = d('sender');
        document.getElementById('m_SenderEmail').value = d('senderemail');
        setSelect('m_OriginCountry', d('origin'));

        document.getElementById('m_ReceiverName').value = d('receiver');
        document.getElementById('m_ReceiverPhone').value = d('receiverphone');
        setSelect('m_DestinationCountry', d('destination'));

        document.getElementById('m_TrackingNumber').value = d('tracking');
        setSelect('m_TransportType', d('transport'));
        document.getElementById('m_Weight').value = d('weight');
        document.getElementById('m_InsuranceValue').value = d('insurance');
        setSelect('m_CargoStatus', d('status'));
        document.getElementById('m_EstimatedDelivery').value = d('estimated');
        document.getElementById('m_Description').value = d('description');
    });
}

function setSelect(id, value) {
    const sel = document.getElementById(id);
    if (!sel) return;
    for (const opt of sel.options) {
        opt.selected = (opt.value === value);
    }
}

function deleteShipment(id, buttonElement) {
    if (confirm("Bu kargo kaydını silmek istediğinize emin misiniz?")) {
        const tokenInput = document.querySelector('input[name="__RequestVerificationToken"]');
        const token = tokenInput ? tokenInput.value : '';

        fetch(`/Operations/Delete?id=${id}`, {
            method: 'POST',
            headers: {
                'RequestVerificationToken': token
            }
        })
            .then(response => response.json())
            .then(data => {
                if (data.success) {
                    const row = buttonElement.closest('tr');
                    if (row) {
                        row.style.transition = "all 0.35s ease";
                        row.style.opacity = "0";
                        row.style.transform = "translateX(20px)";
                        setTimeout(() => {
                            row.remove();
                            const tbody = document.querySelector('.ct-table tbody');
                            if (tbody && tbody.children.length === 0) {
                                window.location.reload();
                            }
                        }, 350);
                    }
                } else {
                    alert("Hata oluştu: " + data.message);
                }
            })
            .catch(error => {
                console.error('Silme isteği gönderilirken hata oluştu:', error);
                alert('İşlem gerçekleştirilemedi.');
            });
    }
}