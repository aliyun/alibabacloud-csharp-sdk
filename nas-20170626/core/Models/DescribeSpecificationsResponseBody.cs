// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.NAS20170626.Models
{
    public class DescribeSpecificationsResponseBody : TeaModel {
        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>BC7C825C-5F65-4B56-BEF6-98C56C7C****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The collection of available specification configurations.</para>
        /// </summary>
        [NameInMap("Specifications")]
        [Validation(Required=false)]
        public DescribeSpecificationsResponseBodySpecifications Specifications { get; set; }
        public class DescribeSpecificationsResponseBodySpecifications : TeaModel {
            [NameInMap("Specification")]
            [Validation(Required=false)]
            public DescribeSpecificationsResponseBodySpecificationsSpecification Specification { get; set; }
            public class DescribeSpecificationsResponseBodySpecificationsSpecification : TeaModel {
                [NameInMap("Specification")]
                [Validation(Required=false)]
                public List<DescribeSpecificationsResponseBodySpecificationsSpecificationSpecification> Specification { get; set; }
                public class DescribeSpecificationsResponseBodySpecificationsSpecificationSpecification : TeaModel {
                    [NameInMap("Invisible")]
                    [Validation(Required=false)]
                    public DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationInvisible Invisible { get; set; }
                    public class DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationInvisible : TeaModel {
                        [NameInMap("Invisible")]
                        [Validation(Required=false)]
                        public List<DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationInvisibleInvisible> Invisible { get; set; }
                        public class DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationInvisibleInvisible : TeaModel {
                            [NameInMap("Condition")]
                            [Validation(Required=false)]
                            public DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationInvisibleInvisibleCondition Condition { get; set; }
                            public class DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationInvisibleInvisibleCondition : TeaModel {
                                [NameInMap("Condition")]
                                [Validation(Required=false)]
                                public List<DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationInvisibleInvisibleConditionCondition> Condition { get; set; }
                                public class DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationInvisibleInvisibleConditionCondition : TeaModel {
                                    [NameInMap("ConditionName")]
                                    [Validation(Required=false)]
                                    public string ConditionName { get; set; }

                                    [NameInMap("ConditionOption")]
                                    [Validation(Required=false)]
                                    public string ConditionOption { get; set; }

                                }

                            }

                        }

                    }

                    [NameInMap("Key")]
                    [Validation(Required=false)]
                    public DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationKey Key { get; set; }
                    public class DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationKey : TeaModel {
                        [NameInMap("Name")]
                        [Validation(Required=false)]
                        public string Name { get; set; }

                        [NameInMap("Option")]
                        [Validation(Required=false)]
                        public DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationKeyOption Option { get; set; }
                        public class DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationKeyOption : TeaModel {
                            [NameInMap("Option")]
                            [Validation(Required=false)]
                            public List<string> Option { get; set; }

                        }

                    }

                    [NameInMap("Name")]
                    [Validation(Required=false)]
                    public string Name { get; set; }

                    [NameInMap("Override")]
                    [Validation(Required=false)]
                    public DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationOverride Override { get; set; }
                    public class DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationOverride : TeaModel {
                        [NameInMap("Override")]
                        [Validation(Required=false)]
                        public List<DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationOverrideOverride> Override { get; set; }
                        public class DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationOverrideOverride : TeaModel {
                            [NameInMap("Condition")]
                            [Validation(Required=false)]
                            public DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationOverrideOverrideCondition Condition { get; set; }
                            public class DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationOverrideOverrideCondition : TeaModel {
                                [NameInMap("Condition")]
                                [Validation(Required=false)]
                                public List<DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationOverrideOverrideConditionCondition> Condition { get; set; }
                                public class DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationOverrideOverrideConditionCondition : TeaModel {
                                    [NameInMap("ConditionName")]
                                    [Validation(Required=false)]
                                    public string ConditionName { get; set; }

                                    [NameInMap("ConditionOption")]
                                    [Validation(Required=false)]
                                    public string ConditionOption { get; set; }

                                }

                            }

                            [NameInMap("Option")]
                            [Validation(Required=false)]
                            public DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationOverrideOverrideOption Option { get; set; }
                            public class DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationOverrideOverrideOption : TeaModel {
                                [NameInMap("Option")]
                                [Validation(Required=false)]
                                public List<string> Option { get; set; }

                            }

                        }

                    }

                    [NameInMap("Relation")]
                    [Validation(Required=false)]
                    public DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationRelation Relation { get; set; }
                    public class DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationRelation : TeaModel {
                        [NameInMap("Relation")]
                        [Validation(Required=false)]
                        public List<DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationRelationRelation> Relation { get; set; }
                        public class DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationRelationRelation : TeaModel {
                            [NameInMap("RelationName")]
                            [Validation(Required=false)]
                            public string RelationName { get; set; }

                            [NameInMap("RelationShip")]
                            [Validation(Required=false)]
                            public DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationRelationRelationRelationShip RelationShip { get; set; }
                            public class DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationRelationRelationRelationShip : TeaModel {
                                [NameInMap("RelationShip")]
                                [Validation(Required=false)]
                                public List<DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationRelationRelationRelationShipRelationShip> RelationShip { get; set; }
                                public class DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationRelationRelationRelationShipRelationShip : TeaModel {
                                    [NameInMap("Key")]
                                    [Validation(Required=false)]
                                    public string Key { get; set; }

                                    [NameInMap("Value")]
                                    [Validation(Required=false)]
                                    public DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationRelationRelationRelationShipRelationShipValue Value { get; set; }
                                    public class DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationRelationRelationRelationShipRelationShipValue : TeaModel {
                                        [NameInMap("Value")]
                                        [Validation(Required=false)]
                                        public List<string> Value { get; set; }

                                    }

                                }

                            }

                        }

                    }

                    [NameInMap("Value")]
                    [Validation(Required=false)]
                    public DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationValue Value { get; set; }
                    public class DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationValue : TeaModel {
                        [NameInMap("Definition")]
                        [Validation(Required=false)]
                        public DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationValueDefinition Definition { get; set; }
                        public class DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationValueDefinition : TeaModel {
                            [NameInMap("Definition")]
                            [Validation(Required=false)]
                            public List<DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationValueDefinitionDefinition> Definition { get; set; }
                            public class DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationValueDefinitionDefinition : TeaModel {
                                [NameInMap("OptionName")]
                                [Validation(Required=false)]
                                public string OptionName { get; set; }

                                [NameInMap("Parameter")]
                                [Validation(Required=false)]
                                public DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationValueDefinitionDefinitionParameter Parameter { get; set; }
                                public class DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationValueDefinitionDefinitionParameter : TeaModel {
                                    [NameInMap("Parameter")]
                                    [Validation(Required=false)]
                                    public List<DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationValueDefinitionDefinitionParameterParameter> Parameter { get; set; }
                                    public class DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationValueDefinitionDefinitionParameterParameter : TeaModel {
                                        [NameInMap("ParameterName")]
                                        [Validation(Required=false)]
                                        public string ParameterName { get; set; }

                                        [NameInMap("Value")]
                                        [Validation(Required=false)]
                                        public long? Value { get; set; }

                                    }

                                }

                            }

                        }

                        [NameInMap("Name")]
                        [Validation(Required=false)]
                        public string Name { get; set; }

                        [NameInMap("Option")]
                        [Validation(Required=false)]
                        public DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationValueOption Option { get; set; }
                        public class DescribeSpecificationsResponseBodySpecificationsSpecificationSpecificationValueOption : TeaModel {
                            [NameInMap("Option")]
                            [Validation(Required=false)]
                            public List<string> Option { get; set; }

                        }

                    }

                }

            }

        }

    }

}
