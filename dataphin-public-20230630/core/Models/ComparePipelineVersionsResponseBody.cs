// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class ComparePipelineVersionsResponseBody : TeaModel {
        /// <summary>
        /// <para>The backend response code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The version snapshots and comparison results.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public ComparePipelineVersionsResponseBodyData Data { get; set; }
        public class ComparePipelineVersionsResponseBodyData : TeaModel {
            /// <summary>
            /// <para>Indicates whether the basic information is consistent. A value of true indicates that the basic information is consistent. A value of false indicates that differences exist.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("BasicInfoEqual")]
            [Validation(Required=false)]
            public bool? BasicInfoEqual { get; set; }

            /// <summary>
            /// <para>The left snapshot.</para>
            /// </summary>
            [NameInMap("Left")]
            [Validation(Required=false)]
            public ComparePipelineVersionsResponseBodyDataLeft Left { get; set; }
            public class ComparePipelineVersionsResponseBodyDataLeft : TeaModel {
                /// <summary>
                /// <para>The normalized JSON object string of the basic information. pipelineName indicates the task name, directory indicates the folder, owner indicates the owner ID, mode indicates the configuration mode, settings indicates the runtime settings object, and enableArrow indicates whether Arrow is enabled. Unset keys may be omitted.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;directory&quot;:&quot;/orders&quot;,&quot;enableArrow&quot;:false,&quot;mode&quot;:&quot;PIPELINE&quot;,&quot;owner&quot;:&quot;12345&quot;,&quot;pipelineName&quot;:&quot;orders_daily&quot;,&quot;settings&quot;:{&quot;speed&quot;:{&quot;concurrent&quot;:5}}}</para>
                /// </summary>
                [NameInMap("BasicInfo")]
                [Validation(Required=false)]
                public string BasicInfo { get; set; }

                /// <summary>
                /// <para>The normalized JSON string of the execution configuration or script. steps indicates the execution steps, and order.hops indicates the connections. Steps, connections, and exception handling relationships are sorted, while column mappings retain their original order. You can directly compare the left and right strings. Incremental updates in graph mode require reassembly according to the Steps and Hops of OAPipelineConfig.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;steps&quot;:[{&quot;name&quot;:&quot;read_orders&quot;,&quot;category&quot;:&quot;reader&quot;,&quot;stepType&quot;:&quot;mysql&quot;,&quot;parameter&quot;:{&quot;table&quot;:&quot;orders&quot;,&quot;column&quot;:[&quot;id&quot;]}},{&quot;name&quot;:&quot;write_orders&quot;,&quot;category&quot;:&quot;writer&quot;,&quot;stepType&quot;:&quot;mysql&quot;,&quot;parameter&quot;:{&quot;table&quot;:&quot;orders_copy&quot;,&quot;column&quot;:[&quot;id&quot;]}}],&quot;order&quot;:{&quot;hops&quot;:[{&quot;from&quot;:&quot;read_orders&quot;,&quot;to&quot;:&quot;write_orders&quot;}]}}</para>
                /// </summary>
                [NameInMap("PipelineConfig")]
                [Validation(Required=false)]
                public string PipelineConfig { get; set; }

                /// <summary>
                /// <para>The normalized JSON object string of the scheduling snapshot. Internal keys include scheduleIntervalType (cycle), cronExpression (scheduling time), and owner (owner ID). The value is {} when no scheduling configuration exists. You can directly compare the left and right strings. The snapshot may contain read-only fields. When updating, select only the keys to be modified that are supported by OAScheduleConfig.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;cronExpression&quot;:&quot;0 0 1 * * ?&quot;}</para>
                /// </summary>
                [NameInMap("ScheduleConfig")]
                [Validation(Required=false)]
                public string ScheduleConfig { get; set; }

                /// <summary>
                /// <para>The commit version number of this side. The current draft does not have a commit version number.</para>
                /// 
                /// <b>Example:</b>
                /// <para>7</para>
                /// </summary>
                [NameInMap("Version")]
                [Validation(Required=false)]
                public int? Version { get; set; }

            }

            /// <summary>
            /// <para>Indicates whether the pipeline configuration is consistent. A value of true indicates that the pipeline configuration is consistent. A value of false indicates that differences exist.</para>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("PipelineConfigEqual")]
            [Validation(Required=false)]
            public bool? PipelineConfigEqual { get; set; }

            /// <summary>
            /// <para>The right snapshot.</para>
            /// </summary>
            [NameInMap("Right")]
            [Validation(Required=false)]
            public ComparePipelineVersionsResponseBodyDataRight Right { get; set; }
            public class ComparePipelineVersionsResponseBodyDataRight : TeaModel {
                /// <summary>
                /// <para>The normalized JSON object string of the basic information. pipelineName indicates the task name, directory indicates the folder, owner indicates the owner ID, mode indicates the configuration mode, settings indicates the runtime settings object, and enableArrow indicates whether Arrow is enabled. Unset keys may be omitted.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;directory&quot;:&quot;/orders&quot;,&quot;enableArrow&quot;:false,&quot;mode&quot;:&quot;PIPELINE&quot;,&quot;owner&quot;:&quot;12345&quot;,&quot;pipelineName&quot;:&quot;orders_daily&quot;,&quot;settings&quot;:{&quot;speed&quot;:{&quot;concurrent&quot;:5}}}</para>
                /// </summary>
                [NameInMap("BasicInfo")]
                [Validation(Required=false)]
                public string BasicInfo { get; set; }

                /// <summary>
                /// <para>The normalized JSON string of the execution configuration or script. steps indicates the execution steps, and order.hops indicates the connections. Steps, connections, and exception handling relationships are sorted, while column mappings retain their original order. You can directly compare the left and right strings. Incremental updates in graph mode require reassembly according to the Steps and Hops of OAPipelineConfig.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;steps&quot;:[{&quot;name&quot;:&quot;read_orders&quot;,&quot;category&quot;:&quot;reader&quot;,&quot;stepType&quot;:&quot;mysql&quot;,&quot;parameter&quot;:{&quot;table&quot;:&quot;orders&quot;,&quot;column&quot;:[&quot;id&quot;]}},{&quot;name&quot;:&quot;write_orders&quot;,&quot;category&quot;:&quot;writer&quot;,&quot;stepType&quot;:&quot;mysql&quot;,&quot;parameter&quot;:{&quot;table&quot;:&quot;orders_copy&quot;,&quot;column&quot;:[&quot;id&quot;]}}],&quot;order&quot;:{&quot;hops&quot;:[{&quot;from&quot;:&quot;read_orders&quot;,&quot;to&quot;:&quot;write_orders&quot;}]}}</para>
                /// </summary>
                [NameInMap("PipelineConfig")]
                [Validation(Required=false)]
                public string PipelineConfig { get; set; }

                /// <summary>
                /// <para>The normalized JSON object string of the scheduling snapshot. Internal keys include scheduleIntervalType (cycle), cronExpression (scheduling time), and owner (owner ID). The value is {} when no scheduling configuration exists. You can directly compare the left and right strings. The snapshot may contain read-only fields. When updating, select only the keys to be modified that are supported by OAScheduleConfig.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{&quot;cronExpression&quot;:&quot;0 0 4 * * ?&quot;}</para>
                /// </summary>
                [NameInMap("ScheduleConfig")]
                [Validation(Required=false)]
                public string ScheduleConfig { get; set; }

                /// <summary>
                /// <para>The right commit version number. If RightVersion is not specified, the latest submitted version is used for BASIC projects, and the latest published version is used for dual-environment projects.</para>
                /// 
                /// <b>Example:</b>
                /// <para>8</para>
                /// </summary>
                [NameInMap("Version")]
                [Validation(Required=false)]
                public int? Version { get; set; }

            }

            /// <summary>
            /// <para>Indicates whether the scheduling configuration is consistent. A value of true indicates that the scheduling configuration is consistent. A value of false indicates that differences exist.</para>
            /// 
            /// <b>Example:</b>
            /// <para>false</para>
            /// </summary>
            [NameInMap("ScheduleConfigEqual")]
            [Validation(Required=false)]
            public bool? ScheduleConfigEqual { get; set; }

        }

        /// <summary>
        /// <para>The HTTP status code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The error message returned when the request fails.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Invalid parameter</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>82E78D6B-AA8F-1FEF-8AA3-5C9DA2A79140</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
