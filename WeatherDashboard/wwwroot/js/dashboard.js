(function () {
    function createLineChart(ctx, label, color, labels, data) {
        return new Chart(ctx, {
            type: 'line',
            data: {
                labels: labels,
                datasets: [{
                    label: label,
                    data: data,
                    borderColor: color,
                    backgroundColor: color + '22',
                    tension: 0.3,
                    pointRadius: 4,
                    pointBackgroundColor: color,
                    pointBorderColor: '#fff',
                    pointHoverRadius: 6
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                scales: {
                    x: {
                        ticks: {
                            maxRotation: 45,
                            minRotation: 45,
                            autoSkip: true,
                            maxTicksLimit: 10
                        }
                    },
                    y: {
                        beginAtZero: false,
                        suggestedMin: 0,          // ajuste conforme o tipo de dado
                        suggestedMax: 100,        // bom para temperatura e umidade
                        ticks: {
                            stepSize: 5,
                            callback: function (value) {
                                return value + (label.includes('Umidade') ? ' %' : ' °C');
                            }
                        }
                    }
                },
                plugins: {
                    tooltip: {
                        enabled: true,
                        callbacks: {
                            label: function (context) {
                                let value = context.parsed.y;
                                let unit = context.dataset.label.includes('Umidade') ? '%' : '°C';
                                return `${context.dataset.label}: ${value.toFixed(1)} ${unit}`;
                            }
                        }
                    }
                }
            }
        });
    }

    async function load() {
        if (!window.dashboardConfig) {
            console.warn('dashboardConfig não encontrado');
            return;
        }

        const { capital, startDate, endDate } = window.dashboardConfig;
        const url = `/Home/Data?capital=${encodeURIComponent(capital)}&startDate=${encodeURIComponent(startDate)}&endDate=${encodeURIComponent(endDate)}`;

        try {
            const resp = await fetch(url, { headers: { 'Accept': 'application/json' } });

            if (!resp.ok) {
                console.error(`Erro na requisição: ${resp.status} ${resp.statusText}`);
                return;
            }

            const json = await resp.json();
            console.log('JSON retornado pela API:', json);

            const items = json.itens || [];
            console.log('Quantidade de itens:', items.length);
            console.log('Primeiro item:', items[0] || 'nenhum');

            // Mapeamento seguro com conversão para número
            const labels = items.map(i => i.dataHora || 'N/A');
            const temperatures = items.map(i => Number(i.temp) || 0);
            const humidities = items.map(i => Number(i.umidade) || 0);

            console.log('Labels:', labels);
            console.log('Temperaturas:', temperatures);
            console.log('Umidades:', humidities);

            const ctxTemp = document.getElementById('graphTemperature');
            const ctxUmi = document.getElementById('humidityGraph');

            if (ctxTemp && temperatures.length > 0 && temperatures.some(v => v !== 0)) {
                createLineChart(ctxTemp, 'Temperatura (°C)', '#2b6cb0', labels, temperatures);
            } else if (ctxTemp) {
                ctxTemp.getContext('2d').font = '14px Arial';
                ctxTemp.getContext('2d').fillStyle = '#a7b1d6';
                ctxTemp.getContext('2d').textAlign = 'center';
                ctxTemp.getContext('2d').fillText('Sem dados de temperatura', ctxTemp.width / 2, ctxTemp.height / 2);
            }

            if (ctxUmi && humidities.length > 0 && humidities.some(v => v !== 0)) {
                createLineChart(ctxUmi, 'Umidade (%)', '#2f855a', labels, humidities);
            } else if (ctxUmi) {
                ctxUmi.getContext('2d').font = '14px Arial';
                ctxUmi.getContext('2d').fillStyle = '#a7b1d6';
                ctxUmi.getContext('2d').textAlign = 'center';
                ctxUmi.getContext('2d').fillText('Sem dados de umidade', ctxUmi.width / 2, ctxUmi.height / 2);
            }

            const tbody = document.querySelector('#tableRecords tbody');
            if (tbody) {
                tbody.innerHTML = '';
                if (items.length === 0) {
                    const tr = document.createElement('tr');
                    tr.innerHTML = `<td colspan="7" style="text-align:center; color:var(--muted);">Nenhum registro encontrado no período</td>`;
                    tbody.appendChild(tr);
                } else {
                    for (const item of items) {
                        const tr = document.createElement('tr');
                        tr.innerHTML = `
                            <td>${item.dataHora || 'N/A'}</td>
                            <td>${Number(item.temp ?? 0).toFixed(1)}</td>
                            <td>${Number(item.tempMin ?? 0).toFixed(1)}</td>
                            <td>${Number(item.tempMax ?? 0).toFixed(1)}</td>
                            <td>${Number(item.umidade ?? 0)}</td>
                            <td>${Number(item.vento ?? 0).toFixed(1)}</td>
                            <td>${Number(item.pressao ?? 0)}</td>
                        `;
                        tbody.appendChild(tr);
                    }
                }
            }
        } catch (err) {
            console.error('Erro ao carregar dados do dashboard:', err);
        }
    }

    document.addEventListener('DOMContentLoaded', load);
})();
