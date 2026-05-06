using CorporateHierarchy.Domain;

namespace CorporateHierarchy.Application;

public class HierarchyAnalyzer : IHierarchyAnalyzer
{
    public int GetMaxDepth(Department? root)
    {
        // TODO: Aluno - implemente o caso base para hierarquia vazia.
        // TODO: Aluno - calcule recursivamente a profundidade de Left e Right.
        // TODO: Aluno - retorne 1 + a maior profundidade encontrada.
        throw new NotImplementedException();
    }

    public int CountDepartments(Department? root)
    {
        // TODO: Aluno - implemente o caso base para hierarquia vazia.
        // TODO: Aluno - conte o departamento atual.
        // TODO: Aluno - some recursivamente os departamentos em Left e Right.
        throw new NotImplementedException();
    }

    public string? FindDepartmentWithMostDirectReports(Department? root)
    {
        // TODO: Aluno - trate a hierarquia vazia.
        // TODO: Aluno - percorra todos os departamentos da arvore.
        // TODO: Aluno - compare quantos subordinados diretos cada departamento possui.
        // TODO: Aluno - em caso de empate, mantenha o primeiro departamento encontrado.
        throw new NotImplementedException();
    }

    private static int CountDirectReports(Department? department)
    {
        // TODO: Aluno - retorne quantos filhos diretos existem em Left e Right.
        throw new NotImplementedException();
    }
}
