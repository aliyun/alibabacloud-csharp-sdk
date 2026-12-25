// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class GetHomoAtomicIndexResponseBody : TeaModel {
        /// <summary>
        /// <para>The error code. A value of OK indicates that the request is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The query result of homologous atomic metrics.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public GetHomoAtomicIndexResponseBodyData Data { get; set; }
        public class GetHomoAtomicIndexResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The groups of homologous atomic metrics divided by source logical tables.</para>
            /// </summary>
            [NameInMap("DerivedAtomicIndexGroups")]
            [Validation(Required=false)]
            public List<GetHomoAtomicIndexResponseBodyDataDerivedAtomicIndexGroups> DerivedAtomicIndexGroups { get; set; }
            public class GetHomoAtomicIndexResponseBodyDataDerivedAtomicIndexGroups : TeaModel {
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
                /// <para>The list of atomic metric IDs in the current source table group. Call GetAtomicIndex for each ID to query details.</para>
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
