.PHONY: test run install

install:
	pip install -e .

test:
	PYTHONPATH=src python -m unittest discover -s tests -v

run:
	python -m standoff_2_external --list
# 264m-7564
# bbe3pc
