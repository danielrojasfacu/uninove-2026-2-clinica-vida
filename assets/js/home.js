const busca = document.querySelector('#busca-especialidade');
const cards = document.querySelectorAll('.lista-especialidades li');
busca.addEventListener('input', () => {
  const termo = busca.value.trim().toLowerCase();
  cards.forEach(card => card.classList.toggle('oculto', !card.textContent.toLowerCase().includes(termo)));
});
