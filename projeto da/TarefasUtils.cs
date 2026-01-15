using System;

internal class TarefasUtils
{
    public static int CreateTarefa(Tarefa t)
    {
        using (var db = new TarefasContext())
        {
            if (t.Id == 0)
            {
                t.Id = db.Tarefas.Count<Tarefa>() + 1;
            }
            db.Tarefas.Add(t);
            db.SaveChanges();
        }

        return t.Id;
    }

    public static Tarefa ReadTarefa(int id)
    {
        Tarefa tarefa = null;
        using (var db = new TarefasContext())
        {
            tarefa = db.Tarefas.Where(t => t.Id == id).FirstOrDefault();
        }

        return tarefa;
    }

    public static void UpdateTarefa(Tarefa tarefa)
    {
        using (var db = new TarefasContext())
        {

            var tarefaAux = db.Tarefas.Where(t => t.Id == tarefa.Id).FirstOrDefault();
            if (tarefaAux != null)
            {
                tarefaAux.Estado = tarefa.Estado;
                tarefaAux.Notas = tarefa.Notas;
                db.SaveChanges();
            }
        }
    }

    public static void DeleteTarefa(Tarefa tarefa)
    {
        using (var db = new TarefasContext())
        {

            var tarefaAux = db.Tarefas.Where(t => t.Id == tarefa.Id).FirstOrDefault();
            if (tarefaAux != null)
            {
                db.Tarefas.Remove(tarefaAux);
                db.SaveChanges();
            }
        }
    }

    public static List<Tarefa> GetTarefas()
    {
        List<Tarefa> tarefas = new List<Tarefa>();
        using (var db = new TarefasContext())
        {
            tarefas = db.Tarefas.ToList<Tarefa>();
        }
        return tarefas;
    }
}
