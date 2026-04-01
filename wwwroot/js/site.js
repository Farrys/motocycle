document.addEventListener("DOMContentLoaded", () => {
  initCatalog();
  initContactMap();
});

async function initCatalog() {
  const chips = document.querySelectorAll("[data-filter]");
  const grid = document.getElementById("catalogGrid");
  if (!chips.length || !grid) return;

  const apiUrl = grid.dataset.apiUrl;
  let items = [];

  if (apiUrl) {
    try {
      const response = await fetch(apiUrl);
      if (response.ok) {
        items = await response.json();
      }
    } catch {
      items = [];
    }
  }

  const renderCard = (item) => `
    <article class="bike-card" data-category="${item.category}">
      <img src="${item.imagePath}" alt="${item.brand} ${item.model}" />
      <div class="bike-card-body">
        <h3>${item.brand} ${item.model}</h3>
        <p>${item.shortDescription}</p>
        <div class="bike-meta">${capitalize(item.category)} · ${item.year}</div>
        <div class="image-credit">Фото: ${item.imageCredit}</div>
        <div class="bike-footer">
          <strong>${formatPrice(item.finalPrice)}</strong>
          <a class="btn btn-small" href="/Catalog/Details/${item.slug}">Открыть</a>
        </div>
      </div>
    </article>`;

  const serverCards = () => Array.from(grid.querySelectorAll("[data-category]"));

  const render = (category) => {
    if (items.length) {
      const filtered = category === "all" ? items : items.filter(item => item.category === category);
      grid.innerHTML = filtered.map(renderCard).join("");
      return;
    }

    serverCards().forEach(card => {
      card.hidden = category !== "all" && card.dataset.category !== category;
    });
  };

  chips.forEach(chip => {
    chip.addEventListener("click", () => {
      chips.forEach(item => item.classList.remove("is-active"));
      chip.classList.add("is-active");
      render(chip.dataset.filter);
    });
  });

  render("all");
}

function initContactMap() {
  const mapElement = document.getElementById("contactsMap");
  if (!mapElement || typeof L === "undefined") return;

  const lat = Number(mapElement.dataset.lat);
  const lng = Number(mapElement.dataset.lng);
  const title = mapElement.dataset.title || "MotoVektor";

  const map = L.map(mapElement).setView([lat, lng], 14);

  L.tileLayer("https://{s}.tile.openstreetmap.org/{z}/{x}/{y}.png", {
    maxZoom: 19,
    attribution: "&copy; OpenStreetMap contributors"
  }).addTo(map);

  L.marker([lat, lng]).addTo(map).bindPopup(title).openPopup();
}

function formatPrice(value) {
  return new Intl.NumberFormat("ru-RU").format(Math.round(Number(value))) + " ₽";
}

function capitalize(value) {
  return value ? value.charAt(0).toUpperCase() + value.slice(1) : "";
}
