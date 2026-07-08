import { useState } from 'react';

type Message = {
    role: 'user' | 'bot';
    text: string;
};

function App() {
    const [messages, setMessages] = useState<Message[]>([]);
    const [input, setInput] = useState('');
    const [loading, setLoading] = useState(false);

    const sendMessage = async () => {
        if (!input.trim()) return;
        const userMsg: Message = { role: 'user', text: input };
        setMessages(prev => [...prev, userMsg]);
        setInput('');
        setLoading(true);

        const res = await fetch(`/api/chat/ask`, {
            method: 'POST',
            headers: { 'Content-Type': 'application/json' },
            body: JSON.stringify({ message: input }),
        });
        const data = await res.json();
        setMessages(prev => [...prev, { role: 'bot', text: data.response }]);
        setLoading(false);
    };

    return (
        <div style={{ maxWidth: 600, margin: '40px auto', fontFamily: 'sans-serif' }}>
            <h2>My AI Chatbot</h2>
            <div style={{ border: '1px solid #ccc', padding: 16, minHeight: 300, marginBottom: 8 }}>
                {messages.map((m, i) => (
                    <p key={i} style={{ color: m.role === 'user' ? 'blue' : 'green' }}>
                        <strong>{m.role === 'user' ? 'You' : 'Bot'}:</strong> {m.text}
                    </p>
                ))}
                {loading && <p style={{ color: 'gray' }}>Bot is typing...</p>}
            </div>
            <input
                value={input}
                onChange={e => setInput(e.target.value)}
                onKeyDown={e => e.key === 'Enter' && sendMessage()}
                style={{ width: '80%', padding: 8 }}
                placeholder="Ask something..."
            />
            <button onClick={sendMessage} style={{ padding: '8px 16px', marginLeft: 8 }}>
                Send
            </button>
        </div>
    );
}

export default App;