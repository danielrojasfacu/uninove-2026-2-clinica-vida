const form = document.querySelector('#form-agendamento');
const cpf = document.querySelector('#cpf');
const data = document.querySelector('#data');
const horario = document.querySelector('#horario');
const resumo = document.querySelector('#resumo-agendamento');

function validarCampo(campo, valido, mensagem) {
  document.querySelector(`#aviso-${campo.id}`).textContent = valido ? '' : mensagem;
  campo.classList.toggle('campo-invalido', !valido);
  return valido;
}

form.addEventListener('submit', event => {
  event.preventDefault();
  const hoje = new Date();
  hoje.setHours(0, 0, 0, 0);
  const escolhida = new Date(`${data.value}T00:00:00`);
  const resultados = [
    validarCampo(cpf, cpf.value.replace(/\D/g, '').length === 11, 'O CPF precisa ter 11 dígitos.'),
    validarCampo(data, escolhida > hoje, 'A consulta precisa ser em uma data futura.'),
    validarCampo(horario, horario.value >= '07:00' && horario.value < '19:00', 'A Clínica Vida+ atende das 07h às 19h.')
  ];
  resumo.classList.add('oculto');
  if (!resultados.every(Boolean) || !form.reportValidity()) return;
  resumo.textContent = `${form.elements.nome.value} agendou ${form.elements.especialidade.value} em ${data.value} às ${horario.value}.`;
  resumo.classList.remove('oculto');
});
