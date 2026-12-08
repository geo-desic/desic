import { tmpdir } from 'node:os'
import { join } from 'node:path'

export const processIdFile = join(tmpdir(), 'desic-e2e.pid') // of the AppHost
