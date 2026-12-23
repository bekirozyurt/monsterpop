module.exports = { apps: [{ name:'monsterpop', cwd:__dirname+'/Website', script:'server.mjs', instances:1, exec_mode:'fork', env:{NODE_ENV:'production',PORT:'3094',HOST:'127.0.0.1'} }] }
