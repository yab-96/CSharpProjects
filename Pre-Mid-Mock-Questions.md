# Window Programming Exam Mockup Questions & Answers

---

## Part 1: Software Development, Methodologies & Principles (Chapter 1)

### 1. Choosing the Right SDLC Model (Scenario-Based & Critical Thinking)

**Question Context:** Imagine two contrasting projects: (A) flight-control software for a commercial aircraft, and (B) a food-delivery mobile app for a startup entering a rapidly changing market.

**Which SDLC model(s) (e.g., Waterfall, Spiral, Agile/Scrum, or RAD) would you recommend for each, and why?**

*   **Project A (Flight-Control Software): Waterfall or Spiral Model**
    *   **Why:** This is a safety-critical system where stability and reliability are paramount. Requirements are unlikely to change once established.
    *   **Waterfall** is good because it requires extensive upfront planning, rigorous documentation, and strict sequential phases.
    *   **Spiral** is even better because it explicitly focuses on **risk analysis** at every stage. You cannot skip testing here; high-risk failures must be caught early through iterative prototypes.
*   **Project B (Food-Delivery Startup App): Agile (Scrum) or RAD**
    *   **Why:** The startup is in a *rapidly changing market*. Requirements will evolve constantly based on customer feedback and competitor moves.
    *   **Agile/Scrum** allows for rapid iterations, continuous feedback, and the ability to pivot features quickly.
    *   **RAD (Rapid Application Development)** is also suitable if they need a working prototype fast to secure funding, though it carries higher risks of architectural issues if scaled too quickly.

**How do requirements stability, risk tolerance, and the timing of testing influence your decision?**

*   **High Stability + Low Risk Tolerance + Late Testing:** Points to **Waterfall** (e.g., Aircraft).
*   **Low Stability + High Risk Tolerance + Continuous Testing:** Points to **Agile** (e.g., Startup app).
*   **High Risk + Need for Early Testing:** Points to **Spiral** (testing happens at the end of every spiral loop).

---

### 2. The Hidden Trade-offs of Rapid Application Development (Logical & Analytical)

**Question Context:** RAD promises faster time-to-market and higher customer satisfaction. However, it carries a "risk of reduced scalability" for large-scale or mission-critical systems.

**Why does skipping extensive upfront planning and relying on rapid prototyping create scalability or reliability problems later on?**

*   **Lack of Architecture:** RAD focuses on getting features working *now* to show the customer. It often skips designing a robust, scalable database or system architecture.
*   **Technical Debt:** Quick fixes and "spaghetti code" are common in rapid prototyping. When the application grows (scales), this messy foundation makes it incredibly difficult to add new features or handle heavy user loads.
*   **Reliability Issues:** Because testing is often rushed or done on the fly rather than systematically planned, edge cases and security vulnerabilities might be missed, leading to crashes or data breaches later.

---

### 3. Balancing Software Development Principles (Critical & Conceptual)

**Question Context:** DRY (Don't Repeat Yourself), KISS (Keep It Simple, Stupid), YAGNI (You Aren't Gonna Need It), and Separation of Concerns.

**Can trying too hard to follow DRY or Separation of Concerns ever violate KISS or YAGNI?**

*   **Yes, absolutely.** This is called **Over-engineering**.

**Example:**

Imagine you are building a simple calculator app.

*   **The KISS/YAGNI approach:** You write a simple `Add()` method that takes two numbers and returns the sum.
*   **The over-engineered DRY/Separation approach:** You decide that in the future, you might need to add different types of numbers (fractions, complex numbers, matrices). So, you create an `IOperand` interface, an `AdditionStrategy` factory, and a `CalculationContext` class just to add 2 + 2.
*   **Result:** You violated **YAGNI** (You *aren't* gonna need matrix addition in a simple calculator) and **KISS** (the code is now insanely complex for a simple task). Sometimes, repeating a few lines of code (violating DRY slightly) is much better than creating a massive, overly complex abstraction layer.

---

### 4. The Economics of Testing and Code Quality (Logical)

**Question Context:** In Waterfall, testing happens late. Modern practices (TDD, CI, peer reviews) emphasize early testing.

**Why is the cost of correcting an error lowest in the early stages and highest after deployment?**

*   **Early Stage (Requirements/Design):** Fixing a typo in a requirement document takes 5 minutes.
*   **Late Stage (Post-Deployment):** If that same error made it into production, you now have to: rewrite code, rewrite tests, redeploy the software, notify customers, handle support tickets, and potentially fix corrupted data. The cost multiplies exponentially (often 100x more expensive).

**How do TDD and code reviews help keep that cost low?**

*   **TDD (Test-Driven Development):** Forces you to write tests *before* code. It ensures every line of code has a purpose and works correctly immediately, preventing bugs from compounding.
*   **Code Reviews:** Catch logical errors, security flaws, and design issues before the code is even merged into the main project. It's a "fail fast, fail cheap" mechanism.

---

## Part 2: .NET Architecture, C#, and Window Programming (Chapter 2)

### 5. MSIL, JIT, and the Platform Independence Paradox (Conceptual & Critical)

**Question Context:** Source code compiles into MSIL (CPU-independent). The JIT compiler converts it to native code. If MSIL is CPU-independent, why are traditional .NET Framework apps platform-dependent on Windows? How did Mono change that?

*   **The Paradox Explained:** While the *instructions* (MSIL) are CPU-independent, the **Execution Environment** is not. A traditional .NET Framework app relies heavily on the Windows Registry, Windows-specific APIs (Win32), and the Windows-specific implementation of the CLR (Common Language Runtime). The MSIL can be understood by any CPU, but it still needs a runtime that can talk to the Operating System. Since the .NET Framework was built *only* for Windows, the app is locked to Windows.
*   **How Mono Changed It:** Mono is an open-source, cross-platform implementation of the .NET framework. It provided a CLR and libraries for Linux, macOS, etc. It allowed the same MSIL to run on non-Windows machines because Mono acted as the translator between the MSIL and the non-Windows OS.

---

### 6. Managed vs. Unmanaged Code & Language Interoperability (Conceptual)

**Question Context:** How does Managed Code (CLR) protect from reliability issues found in Unmanaged Code (Win32)? How do MSIL and CTS allow a team to write in C# and VB.NET simultaneously?

*   **Managed Code Protection:** When code runs inside the CLR, the CLR acts as a strict supervisor.
    *   **Garbage Collection:** It automatically cleans up unused memory, preventing memory leaks (a huge issue in unmanaged C++).
    *   **Type Safety:** It ensures you don't accidentally treat an integer as a memory address.
    *   **Array Bounds Checking:** It stops your program from reading/writing past the end of an array, preventing buffer overflows and crashes.
*   **Language Interoperability (CTS & MSIL):**
    *   **CTS (Common Type System):** Defines a standard set of data types. A `String` in C# and a `String` in VB.NET are mapped to the exact same underlying .NET type (`System.String`).
    *   **MSIL:** Both C# and VB.NET compilers don't compile to machine code; they compile to MSIL. Once it's MSIL, the CLR doesn't care which language it came from. A C# method can easily call a VB.NET method because they are both speaking the same intermediate language.

---

### 7. Solving "DLL Hell": Assemblies, Manifests, and Namespaces (Logical & Conceptual)

**Question Context:** Before .NET, installing one app could overwrite a DLL shared by another. How do Assemblies, Manifests, Strong Names, and the GAC solve this?

*   **The Solution ("Side-by-Side Execution"):**
    *   **Assemblies & Manifests:** In .NET, a DLL is part of an "Assembly." Every assembly contains a **Manifest** (an internal ID card) that lists exactly which versions of other DLLs it needs to run.
    *   **Strong Names:** Assemblies can be given a cryptographic signature (Strong Name). This ensures no one can create a fake "version 2.0" of a DLL and trick your app into using it.
    *   **GAC (Global Assembly Cache):** This is a special folder for shared system DLLs. It allows multiple *different versions* of the exact same DLL to exist side-by-side. App A can use `MathLib v1.0`, and App B can use `MathLib v2.0` simultaneously without conflict.

**Why is it incorrect to use the terms Namespace and Assembly interchangeably?**

*   **Assembly = Physical grouping:** It is the actual `.exe` or `.dll` file on your hard drive. It is the unit of deployment and security.
*   **Namespace = Logical grouping:** It is just a naming convention to organize classes and prevent naming collisions (like `System.IO` or `MyCompany.MyProject`). One Assembly can contain many Namespaces. One Namespace can be spread across many Assemblies.

---

### 8. Abstraction in Data Access: ADO.NET vs. Entity Framework & LINQ (Analytical)

**Question Context:** Why was raw ADO.NET (DataSets, manual connections) considered error-prone? What do developers gain (or trade off) by using Entity Framework?

*   **Why ADO.NET was error-prone:** You had to manually open connections, write raw SQL strings (easy to make typos or SQL injection mistakes), map database columns to C# variables by hand (e.g., `int id = (int)reader["UserID"]`), and manually close connections (forgetting to close one causes memory leaks and crashes).
*   **What Entity Framework (ORM) Provides:** It automatically translates C# objects into database tables. You write `db.Users.Where(u => u.Age > 18)` in C# (using LINQ), and EF generates the SQL for you. It handles connection management automatically.
*   **The Trade-off:** You gain speed of development and cleaner code, but you lose fine-grained control over the exact SQL being executed. Sometimes EF generates inefficient SQL, meaning you have to trade off raw performance for developer convenience.

---

### 9. Under the Hood of Event-Driven Programming (Conceptual & Applied)

**Question Context:** Trace what happens from the moment a user clicks a Button until the code runs. Connect main loop, events, listeners, delegates, and handlers.

1.  **The Main Loop:** The GUI application starts an infinite `while` loop (the Message Pump) that waits for OS messages.
2.  **The Event:** The user physically clicks the mouse. The Operating System detects this hardware interrupt and sends a "Click" message to the application's message queue.
3.  **The Main Loop (Again):** The loop grabs the message and dispatches it to the appropriate Form/Control.
4.  **The Listener/Delegate:** The Button control has an internal list of "listeners." In .NET, this is handled by a **Delegate** (a type-safe function pointer). The Button's "Click" event holds a reference (delegate) to the method that needs to be called.
5.  **The Event Handler:** The delegate invokes the specific **Event Handler** method you wrote in your code (e.g., `button1_Click`), and your code executes.

---

### 10. Designing Desktop Interfaces: SDI vs. MDI vs. Explorer (Applied Design)

**Question Context:** Choose the best interface style for three apps.

1.  **A quick unit-converter utility:** **SDI (Single Document Interface)**
    *   *Why:* It is a small, simple tool. It doesn't need multiple windows or complex navigation. One window, one task.
2.  **A multi-tabbed/multi-window financial spreadsheet editor:** **MDI (Multiple Document Interface) or Tabbed Interface**
    *   *Why:* Users need to compare multiple spreadsheets side-by-side. MDI allows a parent window to contain multiple child windows (spreadsheets) that can be minimized, maximized, or tiled within the main workspace.
3.  **A company employee directory organized by department hierarchy:** **Explorer Interface**
    *   *Why:* This is classic hierarchy data. Use a `TreeView` on the left to show departments (HR, IT, Sales) and a `ListView` or `DataGridView` on the right to show the employee details for the selected department.

**What happens in an MDI application when the parent form is closed, and how do you organize the UI?**

*   When the Parent form closes, **all child forms are automatically closed and destroyed**. You do not need to manually close them.
*   **Organizing the UI:** Use **Container Controls**. Use a `MenuStrip` at the top, a `ToolStrip` for quick actions, and a `StatusStrip` at the bottom. For splitting the UI, use `SplitContainer` or `Panel` controls to dock child windows or navigation bars to the sides
