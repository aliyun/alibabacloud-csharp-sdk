// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class GetHomoBizConditionResponseBody : TeaModel {
        /// <summary>
        /// <para>The error code. A value of OK indicates that the request is normal.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The query result of homogenous business conditions, which includes business condition groups divided by source logical table.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetHomoBizConditionResponseBodyData Data { get; set; }
        public class GetHomoBizConditionResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The homogenous business condition groups divided by source logical table.</para>
            /// </summary>
            [NameInMap("DerivedBizConditionGroups")]
            [Validation(Required=false)]
            public List<GetHomoBizConditionResponseBodyDataDerivedBizConditionGroups> DerivedBizConditionGroups { get; set; }
            public class GetHomoBizConditionResponseBodyDataDerivedBizConditionGroups : TeaModel {
                /// <summary>
                /// <para>The name of the source table.</para>
                /// 
                /// <b>Example:</b>
                /// <para>fct_c21c3ac0af</para>
                /// </summary>
                [NameInMap("GroupKey")]
                [Validation(Required=false)]
                public string GroupKey { get; set; }

                /// <summary>
                /// <para>The list of homogenous business condition IDs corresponding to the current source logical table.</para>
                /// </summary>
                [NameInMap("Ids")]
                [Validation(Required=false)]
                public List<long?> Ids { get; set; }

            }

        }

        /// <summary>
        /// <para>The HTTP status code returned by the backend.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The error message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>75DD06F8-1661-5A6E-B0A6-7E23133BDC60</para>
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
