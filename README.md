# mojyo 语言

mojyo 语言是一门简单的类 C 解释语言。

## 语法

### 算术与优先级

```
> print(1 + 2 * 3);
7
> print((1 + 2) * 3);
9
> print(10 / 4);
2.5
```

### 字符串

```
> print("hello" + " " + "world");
hello world
```

### 比较与逻辑

```
> print(1 == 1);
true
> print(1 != 2);
true
> print(3 > 2);
true
> print(!true);
false
```

### 控制流

```
> if (x > 10) { print("big"); } else { print("small"); }
big
> let i = 0;
> while (i < 3) { print(i); i = i + 1; }
0
1
2
```

### 函数与递归

```
> fn add(a, b) { return a + b; }
> print(add(2, 3));
5
> fn fib(n) { if (n < 2) { return n; } return fib(n - 1) + fib(n - 2); }
> print(fib(10));
55
```

### 闭包

```
> fn makeCounter() { let n = 0; fn inc() { n = n + 1; return n; } return inc; }
> let c = makeCounter();
> print(c());
1
> print(c());
2
```

### 错误路径

```
> print(undefinedVar);
错误：未定义变量 'undefinedVar'
> print(1 / 0);
错误：第 1 行：除零
> let x = ;
错误：第 1 行：期望表达式，实际是 ';'
```