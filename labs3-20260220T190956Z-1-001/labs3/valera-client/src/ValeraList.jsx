// src/ValeraList.jsx
import React, { useState, useEffect } from 'react';
import { useNavigate } from 'react-router-dom';

const ValeraList = () => {
    const [valeras, setValeras] = useState([]);
    const [searchTerm, setSearchTerm] = useState('');
    const [newValeraName, setNewValeraName] = useState('');
    const [showCreateForm, setShowCreateForm] = useState(false);
    
    const navigate = useNavigate();
    
    const API_URL = "http://localhost:5191/api/valera";

    // 1. Загрузка данных
    const fetchValeras = async (search = '') => {
        try {
            const url = search 
                ? `${API_URL}?name=${search}` 
                : API_URL;
            
            const response = await fetch(url);
            if (response.ok) {
                const data = await response.json();
                setValeras(data);
            } else {
                console.error("Ошибка ответа API");
            }
        } catch (error) {
            console.error('Ошибка сети:', error);
        }
    };

    useEffect(() => {
        fetchValeras();
    }, []);

    // 2. Поиск
    const handleSearch = (e) => {
        const value = e.target.value;
        setSearchTerm(value);
        fetchValeras(value);
    };

    // 3. Создание
    const handleCreateValera = async (e) => {
        e.preventDefault();
        try {
            const response = await fetch(API_URL, {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify({ name: newValeraName })
            });

            if (response.ok) {
                setNewValeraName('');
                setShowCreateForm(false);
                fetchValeras(searchTerm); // Обновляем список
            }
        } catch (error) {
            console.error('Не удалось создать Валеру:', error);
        }
    };

    return (
        <div style={{ padding: '20px', fontFamily: 'Arial, sans-serif' }}>
            <h1>Список Валер</h1>

            {/* Поиск и кнопка */}
            <div style={{ marginBottom: '20px', display: 'flex', gap: '10px' }}>
                <input 
                    type="text" 
                    placeholder="Поиск по имени..." 
                    value={searchTerm}
                    onChange={handleSearch}
                    style={{ padding: '8px', fontSize: '16px' }}
                />
                <button 
                    onClick={() => setShowCreateForm(!showCreateForm)}
                    style={{ padding: '8px 16px', cursor: 'pointer' }}
                >
                    {showCreateForm ? 'Отмена' : 'Создать Валеру'}
                </button>
            </div>

            {/* Форма создания */}
            {showCreateForm && (
                <div style={{ border: '1px solid #ccc', padding: '15px', marginBottom: '20px', background: '#f9f9f9' }}>
                    <h3>Новый Валера</h3>
                    <form onSubmit={handleCreateValera}>
                        <div style={{ marginBottom: '10px' }}>
                            <label>Имя: </label>
                            <input 
                                type="text" 
                                required 
                                value={newValeraName}
                                onChange={(e) => setNewValeraName(e.target.value)}
                                style={{ marginLeft: '10px' }}
                            />
                        </div>
                        <button type="submit">Сохранить</button>
                    </form>
                </div>
            )}

            {/* Сетка карточек */}
            <div style={{ display: 'flex', flexWrap: 'wrap', gap: '15px' }}>
                {valeras.map(valera => (
                    <div 
                        key={valera.id} 
                        onClick={() => navigate(`/valera/${valera.id}`)}
                        style={{ 
                            border: '1px solid #ddd', 
                            padding: '15px', 
                            borderRadius: '8px', 
                            cursor: 'pointer',
                            width: '200px',
                            backgroundColor: valera.isHappy ? '#e8f5e9' : '#ffebee',
                            boxShadow: '0 2px 4px rgba(0,0,0,0.1)'
                        }}
                    >
                        <h3 style={{ margin: '0 0 10px 0' }}>{valera.name}</h3>
                        <p style={{ margin: '5px 0' }}>⚡ Энергия: {valera.energy}</p>
                        <p style={{ margin: '5px 0' }}>Mood: {valera.isHappy ? 'Happy 🙂' : 'Sad ☹️'}</p>
                    </div>
                ))}
            </div>
            
            {valeras.length === 0 && <p>Никого нет. Создай первого!</p>}
        </div>
    );
};

export default ValeraList;