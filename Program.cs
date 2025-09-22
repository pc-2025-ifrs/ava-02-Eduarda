using System;

Console.WriteLine("Testando a classe Fracao!");
Console.WriteLine();

// Testando diferentes construtores
var f1 = new Fracao(1, 2);
var f2 = new Fracao(3, 4);
var f3 = new Fracao("2/3");
var f4 = new Fracao(5); // inteiro
var f5 = new Fracao(0.75); // double

Console.WriteLine($"f1: {f1} = {f1.Double}");
Console.WriteLine($"f2: {f2} = {f2.Double}");
Console.WriteLine($"f3: {f3} = {f3.Double}");
Console.WriteLine($"f4: {f4} = {f4.Double}");
Console.WriteLine($"f5: {f5} = {f5.Double}");
Console.WriteLine();

// Testando soma
var soma1 = f1 + f2;
Console.WriteLine($"{f1} + {f2} = {soma1}");

var soma2 = f1 + 1;
Console.WriteLine($"{f1} + 1 = {soma2}");

var soma3 = f1 + "1/4";
Console.WriteLine($"{f1} + 1/4 = {soma3}");
Console.WriteLine();

// Testando comparações
Console.WriteLine($"{f1} == {f2}: {f1 == f2}");
Console.WriteLine($"{f1} != {f2}: {f1 != f2}");
Console.WriteLine($"{f1} < {f2}: {f1 < f2}");
Console.WriteLine($"{f1} > {f2}: {f1 > f2}");
Console.WriteLine();

// Testando propriedades
Console.WriteLine($"f1 é própria: {f1.IsPropria}");
Console.WriteLine($"f1 é imprópria: {f1.IsImpropria}");
Console.WriteLine($"f1 é unitária: {f1.IsUnitaria}");
Console.WriteLine($"f1 é aparente: {f1.IsAparente}");
Console.WriteLine();

// Testando com f4 (inteiro)
Console.WriteLine($"f4 é própria: {f4.IsPropria}");
Console.WriteLine($"f4 é imprópria: {f4.IsImpropria}");
Console.WriteLine($"f4 é unitária: {f4.IsUnitaria}");
Console.WriteLine($"f4 é aparente: {f4.IsAparente}");