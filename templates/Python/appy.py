from flask import Flask, jsonify

app = Flask(__name__)

@app.route('/')
def home():
    return jsonify({
        'message': 'Welcome to {{PROJECT_NAME}}',
        'status': 'running'
    })

if __name__ == '__main__':
    app.run(debug=True)
from flask import Flask, jsonify

app = Flask(__name__)

@app.route('/')
def home():
    return jsonify({
        'message': 'Welcome to {{PROJECT_NAME}}',
        'status': 'running'
    })

if __name__ == '__main__':
    app.run(debug=True)
