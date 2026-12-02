import { LogOut , User} from "lucide-react";
import { useAuth } from "../contexts/AuthContext";

export default function Dashboard() {
    const { user, logout } = useAuth();

    return (
        <div className="min-h-screen bg-slate-950 text-white p-8">
            <div className="max-w-4xl mx-auto">
                <header className="flex items-center justify-between bg-slate-900 border border-slate-800 rounded-2xl p-6">
                    <div className="flex items-center gap-4">
                        <div className="bg-indigo-600/20 p-3 rounded-full">
                            <User className="w-6 h-6 text-indigo-400" />
                        </div>
                        <div>
                            <h1 className="text-xl font-bold">Olá, {user?.nome}</h1>
                            <p className="text-slate-400 text-sm">
                                {user?.email} • <span className="text-indigo-400 font-medium">{user?.role}</span>
                            </p>
                        </div>
                    </div>

                    <button
                        onClick={logout}
                        className="flex items-center gap-2 bg-slate-800 hover:bg-red-500/20 hover:text-red-400 px-4 py-2 rounded-lg text-sm transition cursor-pointer"
                    >
                        <LogOut className="w-4 h-4" />
                        Sair
                    </button>
                </header>

                <div className="mt-6 bg-slate-900 border border-slate-800 rounded-2xl p-6 text-slate-400">
                    Login integrado com a API C# + Supabase funcionando! Próximo passo: telas de Turmas, Disciplinas, Matrículas e Boletim.
                </div>
            </div>
        </div>
    );
}