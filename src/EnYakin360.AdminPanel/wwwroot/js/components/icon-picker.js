/**
 * FontAwesome 6 Icon Picker - Alpine.js Component
 * Usage: <div x-data="iconPicker()" ...>
 */
const FA_ICONS = [
    // Taşımacılık & Araç
    { class: 'fa-solid fa-truck-pickup', label: 'Çekici' },
    { class: 'fa-solid fa-trailer', label: 'Römork' },
    { class: 'fa-solid fa-truck-moving', label: 'Nakliye Kamyonu' },
    { class: 'fa-solid fa-truck-fast', label: 'Hızlı Teslimat' },
    { class: 'fa-solid fa-truck', label: 'Kamyon' },
    { class: 'fa-solid fa-truck-ramp-box', label: 'Yükleme' },
    { class: 'fa-solid fa-truck-front', label: 'Kamyon Önü' },
    { class: 'fa-solid fa-truck-field', label: 'Arazi Kamyonu' },
    { class: 'fa-solid fa-van-shuttle', label: 'Minibüs' },
    { class: 'fa-solid fa-car', label: 'Araba' },
    { class: 'fa-solid fa-car-side', label: 'Araba Yan' },
    { class: 'fa-solid fa-taxi', label: 'Taksi' },
    { class: 'fa-solid fa-bus', label: 'Otobüs' },
    { class: 'fa-solid fa-motorcycle', label: 'Motosiklet' },
    { class: 'fa-solid fa-bicycle', label: 'Bisiklet' },
    { class: 'fa-solid fa-helicopter', label: 'Helikopter' },
    { class: 'fa-solid fa-ship', label: 'Gemi' },
    { class: 'fa-solid fa-ferry', label: 'Feribot' },
    { class: 'fa-solid fa-anchor', label: 'Çapa' },

    // Endüstriyel & İnşaat
    { class: 'fa-solid fa-dolly', label: 'Forklift' },
    { class: 'fa-solid fa-arrow-up-from-ground-water', label: 'Vinç' },
    { class: 'fa-solid fa-industry', label: 'Fabrika' },
    { class: 'fa-solid fa-warehouse', label: 'Depo' },
    { class: 'fa-solid fa-helmet-safety', label: 'Baret' },
    { class: 'fa-solid fa-hammer', label: 'Çekiç' },
    { class: 'fa-solid fa-screwdriver-wrench', label: 'Tamir' },
    { class: 'fa-solid fa-wrench', label: 'İngiliz Anahtarı' },
    { class: 'fa-solid fa-toolbox', label: 'Araç Kutusu' },
    { class: 'fa-solid fa-gears', label: 'Dişliler' },

    // Lastik & Araç Bakım
    { class: 'fa-solid fa-circle-dot', label: 'Lastik' },
    { class: 'fa-solid fa-gas-pump', label: 'Benzin' },
    { class: 'fa-solid fa-oil-can', label: 'Yağ' },
    { class: 'fa-solid fa-charging-station', label: 'Şarj İstasyonu' },
    { class: 'fa-solid fa-car-battery', label: 'Akü' },
    { class: 'fa-solid fa-car-burst', label: 'Kaza' },

    // Ev & Taşınma
    { class: 'fa-solid fa-house', label: 'Ev' },
    { class: 'fa-solid fa-building', label: 'Bina' },
    { class: 'fa-solid fa-box', label: 'Kutu' },
    { class: 'fa-solid fa-boxes-stacked', label: 'Kutular' },
    { class: 'fa-solid fa-boxes-packing', label: 'Paketleme' },
    { class: 'fa-solid fa-pallet', label: 'Palet' },
    { class: 'fa-solid fa-couch', label: 'Kanepe' },
    { class: 'fa-solid fa-bed', label: 'Yatak' },
    { class: 'fa-solid fa-chair', label: 'Sandalye' },
    { class: 'fa-solid fa-door-open', label: 'Açık Kapı' },
    { class: 'fa-solid fa-key', label: 'Anahtar' },

    // Acil & Güvenlik
    { class: 'fa-solid fa-triangle-exclamation', label: 'Uyarı' },
    { class: 'fa-solid fa-bell', label: 'Zil' },
    { class: 'fa-solid fa-siren-on', label: 'Siren' },
    { class: 'fa-solid fa-shield-halved', label: 'Kalkan' },
    { class: 'fa-solid fa-phone', label: 'Telefon' },
    { class: 'fa-solid fa-phone-volume', label: 'Acil Çağrı' },
    { class: 'fa-solid fa-kit-medical', label: 'İlk Yardım' },
    { class: 'fa-solid fa-fire-extinguisher', label: 'Yangın Söndürücü' },
    { class: 'fa-solid fa-life-ring', label: 'Can Simidi' },
    { class: 'fa-solid fa-road', label: 'Yol' },
    { class: 'fa-solid fa-road-barrier', label: 'Bariyer' },

    // Harita & Konum
    { class: 'fa-solid fa-location-dot', label: 'Konum' },
    { class: 'fa-solid fa-map-location-dot', label: 'Harita Konum' },
    { class: 'fa-solid fa-route', label: 'Rota' },
    { class: 'fa-solid fa-compass', label: 'Pusula' },
    { class: 'fa-solid fa-signs-post', label: 'Tabela' },

    // Genel
    { class: 'fa-solid fa-star', label: 'Yıldız' },
    { class: 'fa-solid fa-heart', label: 'Kalp' },
    { class: 'fa-solid fa-bolt', label: 'Şimşek' },
    { class: 'fa-solid fa-clock', label: 'Saat' },
    { class: 'fa-solid fa-calendar', label: 'Takvim' },
    { class: 'fa-solid fa-check-circle', label: 'Onay' },
    { class: 'fa-solid fa-circle-info', label: 'Bilgi' },
    { class: 'fa-solid fa-tag', label: 'Etiket' },
    { class: 'fa-solid fa-tags', label: 'Etiketler' },
    { class: 'fa-solid fa-users', label: 'Kullanıcılar' },
    { class: 'fa-solid fa-user-gear', label: 'Kullanıcı Ayar' },
    { class: 'fa-solid fa-handshake', label: 'Tokalaşma' },
    { class: 'fa-solid fa-money-bill-wave', label: 'Para' },
    { class: 'fa-solid fa-credit-card', label: 'Kredi Kartı' },
    { class: 'fa-solid fa-receipt', label: 'Fiş' },
    { class: 'fa-solid fa-file-invoice', label: 'Fatura' },
    { class: 'fa-solid fa-clipboard-list', label: 'Liste' },
    { class: 'fa-solid fa-chart-line', label: 'Grafik' },
    { class: 'fa-solid fa-globe', label: 'Dünya' },
    { class: 'fa-solid fa-plug', label: 'Fiş/Priz' },
    { class: 'fa-solid fa-leaf', label: 'Yaprak' },
    { class: 'fa-solid fa-recycle', label: 'Geri Dönüşüm' },
    { class: 'fa-solid fa-snowflake', label: 'Klima' },
    { class: 'fa-solid fa-broom', label: 'Temizlik' },
    { class: 'fa-solid fa-paint-roller', label: 'Boya' },
    { class: 'fa-solid fa-faucet-drip', label: 'Tesisat' },
    { class: 'fa-solid fa-plug-circle-bolt', label: 'Elektrik' },
    { class: 'fa-solid fa-camera', label: 'Kamera' },
    { class: 'fa-solid fa-wifi', label: 'Wifi' },
];

function iconPicker(modelCallback) {
    return {
        open: false,
        search: '',
        get filteredIcons() {
            if (!this.search) return FA_ICONS;
            const q = this.search.toLowerCase();
            return FA_ICONS.filter(i => i.label.toLowerCase().includes(q) || i.class.toLowerCase().includes(q));
        },
        selectIcon(iconClass) {
            if (modelCallback) modelCallback(iconClass);
            this.open = false;
            this.search = '';
        },
        clearIcon() {
            if (modelCallback) modelCallback('');
            this.open = false;
            this.search = '';
        }
    };
}
