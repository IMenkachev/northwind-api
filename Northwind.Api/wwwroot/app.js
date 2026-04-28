const { useEffect, useMemo, useState } = React;

const currencyFormatter = new Intl.NumberFormat("en-US", {
  style: "currency",
  currency: "USD",
});

function App() {
  const [search, setSearch] = useState("");
  const [customers, setCustomers] = useState([]);
  const [selectedCustomerId, setSelectedCustomerId] = useState(null);
  const [customerDetail, setCustomerDetail] = useState(null);
  const [isLoadingCustomers, setIsLoadingCustomers] = useState(true);
  const [isLoadingDetail, setIsLoadingDetail] = useState(false);
  const [error, setError] = useState("");

  const selectedCustomer = useMemo(
    () => customers.find((customer) => customer.id === selectedCustomerId),
    [customers, selectedCustomerId]
  );

  useEffect(() => {
    const controller = new AbortController();
    const timer = window.setTimeout(async () => {
      setIsLoadingCustomers(true);
      setError("");

      try {
        const query = search.trim() ? `?search=${encodeURIComponent(search.trim())}` : "";
        const response = await fetch(`/api/customers${query}`, { signal: controller.signal });

        if (!response.ok) {
          throw new Error("Customers could not be loaded.");
        }

        const data = await response.json();
        setCustomers(data);

        if (!data.some((customer) => customer.id === selectedCustomerId)) {
          setSelectedCustomerId(data[0]?.id ?? null);
        }
      } catch (requestError) {
        if (requestError.name !== "AbortError") {
          setError(requestError.message);
        }
      } finally {
        setIsLoadingCustomers(false);
      }
    }, 250);

    return () => {
      window.clearTimeout(timer);
      controller.abort();
    };
  }, [search, selectedCustomerId]);

  useEffect(() => {
    if (!selectedCustomerId) {
      setCustomerDetail(null);
      return;
    }

    const controller = new AbortController();

    async function loadCustomerDetail() {
      setIsLoadingDetail(true);
      setError("");

      try {
        const response = await fetch(`/api/customers/${selectedCustomerId}`, {
          signal: controller.signal,
        });

        if (!response.ok) {
          throw new Error("Customer details could not be loaded.");
        }

        setCustomerDetail(await response.json());
      } catch (requestError) {
        if (requestError.name !== "AbortError") {
          setError(requestError.message);
        }
      } finally {
        setIsLoadingDetail(false);
      }
    }

    loadCustomerDetail();

    return () => controller.abort();
  }, [selectedCustomerId]);

  return React.createElement(
    "main",
    { className: "app-shell" },
    React.createElement(
      "section",
      { className: "customers-panel" },
      React.createElement(
        "div",
        { className: "panel-header" },
        React.createElement("div", null,
          React.createElement("p", { className: "eyebrow" }, "Northwind Traders"),
          React.createElement("h1", null, "Customers")
        ),
        React.createElement("a", { className: "swagger-link", href: "/swagger" }, "API")
      ),
      React.createElement("label", { className: "search-label", htmlFor: "customer-search" }, "Search by customer ID, company, or contact name"),
      React.createElement("input", {
        id: "customer-search",
        className: "search-input",
        type: "search",
        value: search,
        onChange: (event) => setSearch(event.target.value),
        placeholder: "ALFKI, company, or contact name",
      }),
      error && React.createElement("div", { className: "error" }, error),
      React.createElement(
        "div",
        { className: "customer-list", "aria-busy": isLoadingCustomers },
        isLoadingCustomers
          ? React.createElement("div", { className: "muted-state" }, "Loading customers")
          : customers.length === 0
            ? React.createElement("div", { className: "muted-state" }, "No customers found")
            : customers.map((customer) =>
                React.createElement(
                  "button",
                  {
                    key: customer.id,
                    className: `customer-row ${customer.id === selectedCustomerId ? "is-selected" : ""}`,
                    onClick: () => setSelectedCustomerId(customer.id),
                  },
                  React.createElement("span", { className: "customer-name" }, customer.companyName),
                  React.createElement("span", { className: "customer-meta" }, `${customer.id} · ${customer.contactName ?? "No contact"}`),
                  React.createElement("span", { className: "order-count" }, `${customer.orderCount} orders`)
                )
              )
      )
    ),
    React.createElement(
      "section",
      { className: "detail-panel" },
      !selectedCustomer
        ? React.createElement("div", { className: "empty-detail" }, "Select a customer")
        : React.createElement(CustomerDetail, {
            customer: customerDetail,
            fallbackCustomer: selectedCustomer,
            isLoading: isLoadingDetail,
          })
    )
  );
}

function CustomerDetail({ customer, fallbackCustomer, isLoading }) {
  const displayCustomer = customer ?? fallbackCustomer;
  const orders = customer?.orders ?? [];

  return React.createElement(
    React.Fragment,
    null,
    React.createElement(
      "div",
      { className: "detail-header" },
      React.createElement("div", null,
        React.createElement("p", { className: "eyebrow" }, displayCustomer.id),
        React.createElement("h2", null, displayCustomer.companyName),
        React.createElement("p", { className: "detail-subtitle" }, displayCustomer.contactName ?? "No contact name")
      ),
      React.createElement("div", { className: "country-pill" }, displayCustomer.country ?? "Unknown")
    ),
    isLoading
      ? React.createElement("div", { className: "muted-state detail-loading" }, "Loading order history")
      : React.createElement(
          React.Fragment,
          null,
          customer && React.createElement(
            "dl",
            { className: "customer-fields" },
            field("Contact title", customer.contactTitle),
            field("Address", [customer.address, customer.city, customer.postalCode].filter(Boolean).join(", ")),
            field("Phone", customer.phone)
          ),
          React.createElement(
            "div",
            { className: "orders-header" },
            React.createElement("h3", null, "Order history"),
            React.createElement("span", null, `${orders.length} orders`)
          ),
          orders.length === 0
            ? React.createElement("div", { className: "muted-state" }, "No orders found")
            : React.createElement(
                "div",
                { className: "orders-table" },
                React.createElement(
                  "div",
                  { className: "orders-row orders-head" },
                  React.createElement("span", null, "Order"),
                  React.createElement("span", null, "Date"),
                  React.createElement("span", null, "Products"),
                  React.createElement("span", null, "Total")
                ),
                orders.map((order) =>
                  React.createElement(
                    "div",
                    { className: "orders-row", key: order.id },
                    React.createElement("span", null, `#${order.id}`),
                    React.createElement("span", null, order.orderedAt ?? "-"),
                    React.createElement("span", null, order.productCount),
                    React.createElement("span", null, currencyFormatter.format(order.totalValue))
                  )
                )
              )
        )
  );
}

function field(label, value) {
  return React.createElement(
    React.Fragment,
    { key: label },
    React.createElement("dt", null, label),
    React.createElement("dd", null, value || "-")
  );
}

ReactDOM.createRoot(document.getElementById("root")).render(React.createElement(App));
