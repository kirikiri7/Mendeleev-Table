using System;

[Serializable]
public class ElementData
{
    public int atomicNumber;    
    public string symbol;      
    public string name;         
    public float atomicMass;    
    public string category;     
    public string state;        
    public string description;  
}

[Serializable]
public class ElementDatabase
{
    
    public ElementData[] items;
}