# server.py
from flask import Flask, jsonify, request

app = Flask(__name__)

# Начальные данные — список покупок
items = [
    {"id": 1, "name": "Хлеб", "quantity": "1 шт."},
    {"id": 2, "name": "Молоко", "quantity": "2 л"},
    {"id": 3, "name": "Яйца", "quantity": "10 шт."}
]

next_id = 4  # Следующий свободный ID

# GET /items — получить весь список покупок
@app.route('/items', methods=['GET'])
def get_items():
    return jsonify(items)

# POST /items — добавить новую покупку
@app.route('/items', methods=['POST'])
def add_item():
    global next_id
    data = request.get_json()
    new_item = {
        "id": next_id,
        "name": data.get("name", ""),
        "quantity": data.get("quantity", "")
    }
    items.append(new_item)
    next_id += 1
    return jsonify(new_item), 201

# PUT /items/<id> — обновить существующую покупку
@app.route('/items/<int:item_id>', methods=['PUT'])
def update_item(item_id):
    data = request.get_json()
    for item in items:
        if item["id"] == item_id:
            item["name"] = data.get("name", item["name"])
            item["quantity"] = data.get("quantity", item["quantity"])
            return jsonify(item)
    return jsonify({"error": "Item not found"}), 404

# DELETE /items/<id> — удалить покупку
@app.route('/items/<int:item_id>', methods=['DELETE'])
def delete_item(item_id):
    global items
    items = [item for item in items if item["id"] != item_id]
    return jsonify({"status": "deleted"}), 200

if __name__ == '__main__':
    # host='0.0.0.0' — чтобы сервер был доступен по сети,
    # а не только с localhost
    app.run(host='0.0.0.0', port=5000, debug=True)