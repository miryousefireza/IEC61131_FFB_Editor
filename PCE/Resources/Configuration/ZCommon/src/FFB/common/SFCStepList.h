
// #include <iostream>
// #include <stdexcept>
// #include <algorithm>   // for std::copy, std::copy_backward

class SFCStep;

class SFCStepList {
private:
    SFCStep** data;          // dynamic array
    size_t sz;        // current number of elements
    size_t cap;       // allocated capacity

    void reserve(size_t new_cap);
public:
    // --- Constructors / Destructor ---
    SFCStepList();

    ~SFCStepList();

    // Copy constructor
    SFCStepList(const SFCStepList& other);

    // Copy assignment
    SFCStepList& operator=(SFCStepList& other);

    // Move constructor
    SFCStepList(SFCStepList&& other);

    // Move assignment
    SFCStepList& operator=(SFCStepList&& other);

    void swap(SFCStepList& other);

    // --- Capacity ---
    size_t size();
    bool empty();
    size_t capacity();

    void resize(size_t count, SFCStep*& value);

    // --- Element access (list does not have [], but we add for convenience) ---
    SFCStep*& front();
    SFCStep*& back();
    SFCStep*& operator[](size_t index);

    // --- Modifiers ---
    void push_back(SFCStep*& value);
    void push_front(SFCStep*& value);
    void pop_back();
    void pop_front();
    void insert(size_t pos, const SFCStep*& value);
    void erase(size_t pos);
    void clear();    // --- Simple iterator support (to mimic list) ---
    using iterator = SFCStep**;
    using const_iterator = const SFCStep**;

    iterator insert(iterator pos, SFCStep** first, SFCStep** last);
    iterator begin(); 
    iterator end();

    void unique();
    void remove(SFCStep* value);
};


