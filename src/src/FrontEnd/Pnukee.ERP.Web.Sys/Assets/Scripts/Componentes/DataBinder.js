function DataBinder(ContextElementSelector) {

    let _BindElements;

    const Me = {

        Init: () => {
            _BindElements = window.$('[data-bind]', window.$(ContextElementSelector));
        },
        FormBind: (Model) => {
            _BindElements.each((i, o) => {

                const Key = o.dataset.bind;

                if (Key.indexOf('.') >= 0) {
                    const Levels = Key.split('.');
                    let SubModel = Model;
                    Levels.forEach((l) => {

                        if (Me.IsInvalid(SubModel)) {
                            return;
                        }


                        if (SubModel.hasOwnProperty(l)) {
                            SubModel = SubModel[l];
                        }
                    });

                    Me.SetElement(o, SubModel);


                }
                if (Model.hasOwnProperty(Key)) {
                    Me.SetElement(o, Model[Key]);
                }
            });
        },
        ModelBind: (Model, CriarProp = true) => {

            if (CriarProp) {
                Model = Model || {};
            }

            _BindElements.each((i, o) => {

                const Key = o.dataset.bind;

                if (Key.indexOf('.') >= 0) {
                    const Levels = Key.split('.');
                    Me.DeepCreate(Model, Levels, o);
                    return;
                }

                Me.SetModel(Key, o, Model, CriarProp);
            });


        },
        DeepCreate: (Model, Levels, Element) => {

            if (!Model.hasOwnProperty(Levels[0])) {
                Model[Levels[0]] = {}
            }

            const Key0 = Levels.shift();
            if (Levels.length > 0) {
                if (Me.IsInvalid(Model[Key0])) {
                    Model[Key0] = {};
                }
                Me.DeepCreate(Model[Key0], Levels, Element);
                return;
            }

            Me.SetModel(Key0, Element, Model, true);


        },
        SetElement: (Element, ModelVal) => {

            let Value = ModelVal;
            if (Me.IsInvalid(Value)) {
                Value = '';
            }

            if (Me.IsForm(Element)) {
                Me.SetFormElement(Element, Value);
            } else {
                Element.innerText = Value;
            }
        },
        SetFormElement: (Element, ModelVal) => {

            switch (Element.tagName.toLowerCase()) {
                case 'input':
                    if (Element.type === 'checkbox') {
                        if (typeof ModelVal === 'boolean') {

                            if (Element.switch) {
                                Element.switch.setStatus(ModelVal);
                            } else {
                                Element.checked = ModelVal;
                            }
                            return;
                        }
                    }

                    if (Element.type === 'radio') {
                        Element.checked = Element.name === ModelVal;
                        return;
                    }
                    Element.value = ModelVal;
                    break;
                case 'textarea':
                case 'button':
                    Element.innerText = ModelVal;
                    break;
                case 'select':
                    window.JSCore.Combos.SelecionarPeloValue(Element, ModelVal);
            }

        },
        IsForm: function (Element) {
            const Tags = ['input', 'select', 'button', 'textarea'];
            return Tags.includes(Element.tagName.toLowerCase());
        },
        SetModel: (Key, Element, Model, CriarProp) => {

            if (!CriarProp && !Model.hasOwnProperty(Key)) {
                return;
            }

            Model[Key] = Me.ExtractElementVal(Element);


        },
        ExtractElementVal: function (Element) {

            if (Me.IsForm(Element)) {
                return Me.ExtractFormElementVal(Element);
            } else {
                return Element.innerText;
            }

        },
        ExtractFormElementVal: (Element) => {

            switch (Element.tagName.toLowerCase()) {
                case 'input':
                    switch (Element.type) {
                        case 'checkbox':
                            if (!Element.dataset.bindType || Element.dataset.bindType === 'bool') {
                                if (!Element.dataset.bindSource || Element.dataset.bindSource === 'checked') {
                                    return Element.checked;
                                } else {
                                    return (Element.attributes[Element.dataset.bindSource]);
                                }
                            } else if (Element.dataset.bindType === 'int') {
                                if (Element.dataset.bindSource) {
                                    return (Me.TryInt(Element.attributes[Element.dataset.bindSource], Element.dataset.bindNull));
                                } else {
                                    return Me.TryInt(Element.value, Element.dataset.bindNull);
                                }
                            }

                        case 'radio':

                            if (!Element.dataset.bindType || Element.dataset.bindType === 'bool') {
                                if (!Element.dataset.bindSource || Element.dataset.bindSource === 'checked') {
                                    return window.$(':checked', Element).val();
                                } else {
                                    return (Element.attributes[Element.dataset.source]);
                                }
                            } else if (Element.dataset.bindType === 'int') {
                                if (Element.dataset.bindSource) {
                                    return (Me.TryInt(Element.attributes[Element.dataset.bindSource], Element.dataset.bindNull));
                                } else {
                                    return Me.TryInt(Element.value, Element.dataset.bindNull);
                                }
                            }
                    }
                    break;
                case 'textarea':
                case 'button':
                    if (Element.dataset.type === 'int') {
                        if (Element.dataset.source) {
                            return (Me.TryInt(Element.attributes[Element.dataset.source]));
                        } else {
                            return Me.TryInt(Element.innerText);
                        }

                    }
                    return Element.innerText;
                case 'select': {
                    const Ret = window.JSCore.Combos.ObterSelecao(Element).value;
                    if (Element.dataset.type === 'int') {
                        if (Element.dataset.source) {
                            return (Me.TryInt(Element.attributes[Element.dataset.source], Element.dataset.bindNull));
                        } else {
                            return Me.TryInt(Ret, Element.dataset.bindNull);
                        }

                    }

                    return Ret;
                }
                    break;
            }

            {
                const Ret = Element.value;
                if (Element.dataset.type === 'int') {
                    if (Element.dataset.source) {
                        return (Me.TryInt(Element.attributes[Element.dataset.source], Element.dataset.bindNull));
                    } else {
                        return Me.TryInt(Ret, Element.dataset.bindNull);
                    }

                }

                return Ret;
            }

        },
        IsInvalid: (Obj) => {

            return Obj === null || Obj === undefined;
        },
        TryInt: (Value, CanBeNull) => {

            if (isNaN(Value)) {

                if (!CanBeNull || CanBeNull === 'true') {
                    return null;
                }

                return NaN;
            }

            return parseInt(Value);
        }
    }

    Me.Init();

    return {
        FormBind: Me.FormBind,
        ModelBind: Me.ModelBind
    };


}