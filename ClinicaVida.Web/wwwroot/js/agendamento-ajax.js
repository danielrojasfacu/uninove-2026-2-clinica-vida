const especialidade = document.querySelector('#especialidadeId');
const medico = document.querySelector('#medicoId');
const data = document.querySelector('#data');
const caixa = document.querySelector('#horarios');
const horarioEscolhido = document.querySelector('#horarioEscolhido');

async function buscarJson(url) {
  const resposta = await fetch(url);
  if (!resposta.ok) throw new Error(`O servidor respondeu ${resposta.status}`);
  return resposta.json();
}

if (especialidade) {
  especialidade.addEventListener('change', async () => {
    document.querySelector('#especialidadeEscolhida').value = especialidade.value;
    medico.replaceChildren(new Option('Carregando...', ''));
    if (!especialidade.value) { medico.replaceChildren(new Option('Selecione a especialidade', '')); return; }
    try {
      const medicos = await buscarJson(`/Consultas/MedicosPorEspecialidade?especialidadeId=${encodeURIComponent(especialidade.value)}`);
      medico.replaceChildren(new Option('Selecione o médico', ''));
      medicos.forEach(m => medico.add(new Option(`${m.nome} (${m.crm})`, m.id)));
    } catch (erro) {
      console.error(erro);
      medico.replaceChildren(new Option('Não foi possível carregar', ''));
    }
  });
}

if (data) {
  data.addEventListener('change', async () => {
    horarioEscolhido.value = '';
    caixa.textContent = '';
    if (!data.value || !medico.value) return;
    caixa.textContent = 'Carregando horários...';
    try {
      const horarios = await buscarJson(`/Consultas/HorariosDisponiveis?medicoId=${encodeURIComponent(medico.value)}&data=${encodeURIComponent(data.value)}`);
      caixa.textContent = '';
      if (!horarios.length) { caixa.textContent = 'Nenhum horário livre nesta data. Escolha outro dia.'; return; }
      horarios.forEach(hora => {
        const botao = document.createElement('button');
        botao.type = 'button'; botao.className = 'horario'; botao.textContent = hora;
        botao.addEventListener('click', () => {
          caixa.querySelectorAll('.horario').forEach(item => item.classList.remove('selecionado'));
          botao.classList.add('selecionado'); horarioEscolhido.value = hora;
        });
        caixa.appendChild(botao);
      });
    } catch (erro) { console.error(erro); caixa.textContent = 'Não foi possível carregar os horários. Tente novamente.'; }
  });
}
