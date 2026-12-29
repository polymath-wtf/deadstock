"""Build the four art-review GLBs and check them after serialization."""
import sys

import boss
import electrician
import heavy
import walker
from check import verify
from mesh import ROOT


if __name__ == '__main__':
    models = {module.__name__:module for module in (walker,electrician,heavy,boss)}
    for name in sys.argv[1:] or models:
        models[name].build().write(ROOT/(name+'.glb'))
        verify(name)
