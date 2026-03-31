using System;

// 父類別
// 修正點 1: 類別名稱後面不要加 ()，那是 C# 12 的 Primary Constructor 語法，
// 如果加了，下面就不能再手動寫 public Person() 建構子。
public class Person
{
    public string Name = "姓氏";

    public Person(string n)
    {
        Name = n;
    }
}

// 子類別繼承自 Person
public class Student : Person
{
    public string stdname = "名字";
    public Student(string n) : base("王") //呼叫父類別的建構子，不寫也會預設呼叫
    {
        stdname = Name+n;
    }
}