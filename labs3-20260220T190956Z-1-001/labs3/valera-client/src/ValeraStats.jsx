import React, { useState, useEffect } from 'react';
import { useParams, useNavigate } from 'react-router-dom';

const ValeraStats = () => {
    const { id } = useParams(); // Получаем ID из URL
    const navigate = useNavigate();
    const [valera, setValera] = useState(null);
    const [error, setError] = useState('');

    const API_URL = "http://localhost:5191/api/valera"; // ⚠️ ПРОВЕРЬ СВОЙ ПОРТ!

    // Загрузка данных
    const fetchValera = async () => {
        try {
            const res = await fetch(`${API_URL}/${id}`);
            if (res.ok) {
                const data = await res.json();
                setValera(data);
                setError('');
            } else {
                setError('Валера не найден');
            }
        } catch (err) {
            console.error(err);
        }
    };

    useEffect(() => {
        fetchValera();
    }, [id]);

    // Выполнение действия
    const handleAction = async (actionType) => {
        try {
            const res = await fetch(`${API_URL}/${id}/action?type=${actionType}`, {
                method: 'POST'
            });

            if (res.ok) {
                // Если успешно, обновляем данные (можно взять из ответа или перезапросить)
                const updatedValera = await res.json();
                setValera(updatedValera);
                setError('');
            } else {
                // Если сервер вернул ошибку (например, "Нельзя работать пьяным")
                const text = await res.text();
                setError(text);
            }
        } catch (err) {
            console.error(err);
        }
    };

    if (!valera) return <div>Загрузка...</div>;

    // Компонент для полоски прогресса
    const ProgressBar = ({ label, value, color, max = 100 }) => (
        <div style={{ marginBottom: '10px' }}>
            <div style={{ display: 'flex', justifyContent: 'space-between' }}>
                <strong>{label}:</strong>
                <span>{value} / {max}</span>
            </div>
            <div style={{ width: '100%', backgroundColor: '#eee', height: '20px', borderRadius: '5px' }}>
                <div style={{
                    width: `${Math.min(Math.max(value, 0), 100)}%`, // от 0 до 100%
                    backgroundColor: color,
                    height: '100%',
                    borderRadius: '5px',
                    transition: 'width 0.3s'
                }}></div>
            </div>
        </div>
    );

    // Условия для блокировки кнопки работы
    const canWork = valera.fatigue < 10 && valera.alcohol < 50;

    return (
        <div style={{ maxWidth: '600px', margin: '20px auto', fontFamily: 'Arial' }}>
            <button onClick={() => navigate('/')}>← Назад к списку</button>
            
            <h1 style={{ textAlign: 'center' }}>{valera.name}</h1>
            
            {/* Статистика */}
            <div style={{ border: '1px solid #ccc', padding: '20px', borderRadius: '10px', marginBottom: '20px' }}>
                <ProgressBar label="❤️ Здоровье" value={valera.health} color="#4caf50" />
                <ProgressBar label="🍺 Алкоголь" value={valera.alcohol} color="#f44336" />
                <ProgressBar label="😄 Жизнерадостность" value={valera.cheerfulness} color="#ff9800" />
                <ProgressBar label="💤 Усталость" value={valera.fatigue} color="#607d8b" />
                <h3>💰 Деньги: {valera.money} $</h3>
            </div>

            {/* Ошибки */}
            {error && <div style={{ color: 'red', marginBottom: '10px', textAlign: 'center' }}>⚠️ {error}</div>}

            {/* Кнопки действий */}
            <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '10px' }}>
                <button 
                    onClick={() => handleAction('work')} 
                    disabled={!canWork}
                    style={{ padding: '10px', cursor: canWork ? 'pointer' : 'not-allowed', opacity: canWork ? 1 : 0.5 }}
                >
                    💼 Пойти на работу
                </button>
                
                <button onClick={() => handleAction('nature')}>🌳 Созерцать природу</button>
                <button onClick={() => handleAction('wine')}>🍷 Вино и сериалы</button>
                <button onClick={() => handleAction('bar')}>🍺 В бар</button>
                <button onClick={() => handleAction('marginal')}>🧟 Выпить с маргиналами</button>
                <button onClick={() => handleAction('sing')}>🎤 Петь в метро</button>
                <button onClick={() => handleAction('sleep')} style={{ gridColumn: 'span 2', background: '#e3f2fd' }}>🛏 Спать</button>
            </div>
        </div>
    );
};

export default ValeraStats;