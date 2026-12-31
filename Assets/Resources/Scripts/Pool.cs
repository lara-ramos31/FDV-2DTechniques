using UnityEngine;

public delegate GameObject CreateFunc();
public delegate void ObjFunc(GameObject obj);

// This is for objects that internally use a pool
// It is also used by pooled objects to release themselves
public interface IPool
{
    int CountActive { get; }
    GameObject Get();
    void Release(GameObject obj);
}

// This is for objects that may belong to a pool
public interface IPoolInitializable
{
    void Init(IPool pool);
}
