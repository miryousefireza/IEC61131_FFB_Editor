

void SFCStepList::reserve(size_t new_cap)
{
    if (new_cap <= cap)
        return;
    SFCStep **new_data = static_cast<SFCStep**>(z_cpp_new_arr(new_cap * sizeof(SFCStep*)));
    for (size_t i = 0; i < sz; ++i)
        new_data[i] = data[i];
    z_cpp_delete_arr(data, cap * sizeof(SFCStep*));    
    data = new_data;
    cap = new_cap;
}

SFCStepList::SFCStepList() : data(nullptr), sz(0), cap(0)
{
}

SFCStepList::~SFCStepList()
{
    z_cpp_delete_arr(data, cap * sizeof(SFCStep*)); 
}

// Copy constructor
SFCStepList::SFCStepList(const SFCStepList &other) : data(nullptr), sz(other.sz), cap(other.sz)
{
    if (sz > 0)
    {
        data = static_cast<SFCStep**>(z_cpp_new_arr(cap * sizeof(SFCStep*)));
        for (size_t i = 0; i < sz; i++)
            data[i] = other.data[i];
    }
}

// Copy assignment
SFCStepList &SFCStepList::operator=(SFCStepList &other)
{
    if (this != &other)
    {
        SFCStepList temp(other);
        swap(temp);
    }
    return *this;
}

// Move constructor
SFCStepList::SFCStepList(SFCStepList &&other) noexcept : data(nullptr), sz(0), cap(0)
{
    swap(other);
}

// Move assignment
SFCStepList &SFCStepList::operator=(SFCStepList &&other) noexcept
{
    if (this != &other)
    {
        z_cpp_delete_arr(data, cap * sizeof(SFCStep*)); 
        data = other.data;
        sz = other.sz;
        cap = other.cap;
        other.data = nullptr;
        other.sz = other.cap = 0;
    }
    return *this;
}

void SFCStepList::swap(SFCStepList &other) noexcept
{
    std::swap(data, other.data);
    std::swap(sz, other.sz);
    std::swap(cap, other.cap);
}

// --- Capacity ---
size_t SFCStepList::size()
{
    return sz;
}
bool SFCStepList::empty()
{
    return sz == 0;
}
size_t SFCStepList::capacity()
{
    return cap;
}

void SFCStepList::resize(size_t count, SFCStep *&value)
{
    if (count < sz)
    {
        for (size_t i = count; i < sz; ++i)
        {
            // data[i]->~SFCStep();
            // z_cpp_delete(data[i], sizeof(SFCStep));             
        }
    }
    else if (count > sz)
    {
        reserve(count);
        for (size_t i = sz; i < count; ++i)
            data[i] = value; // placement new
    }
    sz = count;
}

// --- Element access (list does not have [], but we add for convenience) ---
SFCStep *&SFCStepList::front()
{
    static SFCStep* dummy = nullptr;
    if (empty())
    {
        log_print("\empty list");
        return dummy;
    }
    return data[0];
}

SFCStep *&SFCStepList::back()
{
    static SFCStep* dummy = nullptr;
    if (empty())
    {
        log_print("\empty list");
        return dummy;
    }
    return data[sz - 1];
}

// Random access (not in std::list, but available here because of array)
SFCStep *&SFCStepList::operator[](size_t index)
{
    return data[index];
}

// --- Modifiers ---
void SFCStepList::push_back(SFCStep *&value)
{
    if (sz == cap)
        reserve(cap == 0 ? 1 : cap * 2);
    data[sz] = value; // construct in place
    ++sz;
}

void SFCStepList::push_front(SFCStep *&value)
{
    if (sz == cap)
        reserve(cap == 0 ? 1 : cap * 2);
    // shift all elements to the right by 1
    for (size_t i = sz; i > 0; --i)
        data[i] = data[i - 1];
    data[0] = value;
    ++sz;
}

void SFCStepList::pop_back()
{
    if (empty())
    {
        log_print("\pop_back on empty list");
        return;
    }
    // data[sz - 1]->~SFCStep();
    // z_cpp_delete(data[sz - 1], sizeof(SFCStep));             
    --sz;
}

void SFCStepList::pop_front()
{
    if (empty())
    {
        log_print("\pop_front on empty list");
        return;
    }
    // data[0]->~SFCStep();
    // z_cpp_delete(data[0], sizeof(SFCStep));
    for (size_t i = 0; i < sz - 1; ++i)
        data[i] = data[i + 1];
    --sz;
}

void SFCStepList::insert(size_t pos, const SFCStep *&value)
{
    if (pos > sz)
    {
        log_print("insert position out of range");
        return;
    }
    if (sz == cap)
        reserve(cap == 0 ? 1 : cap * 2);
    // shift elements from pos to the right
    for (size_t i = sz; i > pos; i--)
        data[i] = data[i - 1];
    data[pos] = (SFCStep *)value;
    ++sz;
}

void SFCStepList::erase(size_t pos)
{
    if (pos >= sz)
    {
        log_print("\erase position out of range");
        return;
    }
    // data[pos]->~SFCStep();
    // z_cpp_delete(data[pos], sizeof(SFCStep));             
    for (size_t i = pos; i < sz - 1; ++i)
        data[i] = data[i + 1];
    --sz;
}

void SFCStepList::clear()
{
    for (size_t i = 0; i < sz; i++)
    {
        // data[i]->~SFCStep();
        // z_cpp_delete(data[i], sizeof(SFCStep));             
    }
    sz = 0;
}

SFCStepList::iterator SFCStepList::begin()
{
    return data;
}

SFCStepList::iterator SFCStepList::end()
{
    return data + sz;
}

SFCStepList::iterator SFCStepList::insert(iterator pos, SFCStep **first, SFCStep **last)
{
    if (pos < begin() || pos > end())
    {
        log_print("insert position out of range");
    }

    size_t index = pos - begin(); // position as index
    size_t count = std::distance(first, last);
    if (count == 0)
        return begin() + index;

    // Ensure enough capacity
    if (sz + count > cap)
    {
        size_t new_cap = std::max(cap * 2, sz + count);
        reserve(new_cap);
    }

    // Shift elements from index to end() right by 'count' positions
    for (size_t i = sz; i > index; --i)
    {
        // Move-construct and destroy later, or just relocate
        data[i + count - 1] = data[i - 1];
    }

    // Copy the range into the gap
    size_t i = index;
    for (SFCStep **it = first; it != last; ++it, ++i)
    {
        data[i] = *it; // copy-construct into free memory
    }

    sz += count;
    return begin() + index;
}

void SFCStepList::unique()
{
    if (sz < 2)
        return;

    size_t write = 1; // position to write next unique element
    for (size_t read = 1; read < sz; ++read)
    {
        if (!(data[read] == data[write - 1]))
        {
            // move or copy current element to write position
            if (write != read)
                data[write] = data[read];
            ++write;
        }
    }
    // destroy the excess elements
    for (size_t i = write; i < sz; ++i)
    {
        // data[i]->~SFCStep();
        // z_cpp_delete(data[i], sizeof(SFCStep));             
    }
    sz = write;
}

void SFCStepList::remove(SFCStep *value)
{
    size_t write = 0;
    for (size_t read = 0; read < sz; ++read)
    {
        if (!(data[read] == value))
        {
            if (write != read)
                data[write] = data[read];
            ++write;
        }
    }
    // Destroy the removed elements
    for (size_t i = write; i < sz; ++i)
    {
        // data[i]->~SFCStep();
        // z_cpp_delete(data[i], sizeof(SFCStep));             
    }
    sz = write;
}
