const totalPrice = 1834920;

function formatPrice(value){
  return new Intl.NumberFormat("ru-RU").format(Math.round(value)) + " ₽";
}

function calcMonthly(total, months, initialPayment){
  const remaining = Math.max(total - initialPayment, 0);
  const coefficient = months === 12 ? 1.06 : months === 24 ? 1.11 : 1.17;
  return (remaining * coefficient) / months;
}

document.addEventListener("DOMContentLoaded", () => {
  const calcBtn = document.getElementById("calcBtn");
  const initialPayment = document.getElementById("initialPayment");
  const months = document.getElementById("months");
  const financeResult = document.getElementById("financeResult");

  const update = () => {
    const payment = calcMonthly(totalPrice, Number(months.value), Number(initialPayment.value || 0));
    financeResult.textContent = "Платёж в месяц: " + formatPrice(payment);
  };

  calcBtn.addEventListener("click", update);
  update();

  const form = document.getElementById("orderForm");
  const ok = document.getElementById("orderSuccess");
  const error = document.getElementById("orderError");

  form.addEventListener("submit", (event) => {
    event.preventDefault();
    const name = document.getElementById("customerName").value.trim();
    const email = document.getElementById("customerEmail").value.trim();
    const valid = name.length >= 2 && /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(email);

    ok.hidden = !valid;
    error.hidden = valid;
  });
});
