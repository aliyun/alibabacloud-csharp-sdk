// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataphin_public20230630.Models
{
    public class BatchCreateDerivedIndexesResponseBody : TeaModel {
        /// <summary>
        /// <para>The result code of the request. If the request fails, check Message to troubleshoot parameter, permission, or business validation errors.</para>
        /// 
        /// <b>Example:</b>
        /// <para>OK</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The mapping between the created derived metrics and their corresponding aggregate tables.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public BatchCreateDerivedIndexesResponseBodyData Data { get; set; }
        public class BatchCreateDerivedIndexesResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The items. The order corresponds one-to-one with Command.Items, matching by the same index starting from the first element.</para>
            /// </summary>
            [NameInMap("Items")]
            [Validation(Required=false)]
            public List<BatchCreateDerivedIndexesResponseBodyDataItems> Items { get; set; }
            public class BatchCreateDerivedIndexesResponseBodyDataItems : TeaModel {
                /// <summary>
                /// <para>The ID of the newly created derived metric for this item. It can be used individually for UpdateDerivedIndex, or aggregated into DerivedIndexIdList to call SubmitDerivedIndex.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223556</para>
                /// </summary>
                [NameInMap("DerivedIndexId")]
                [Validation(Required=false)]
                public long? DerivedIndexId { get; set; }

                /// <summary>
                /// <para>The ID of the aggregate table to which this item belongs. Multiple items may share the same aggregate table. Pass this value to the ModelId parameter of GetSummaryTable. Do not put it into DerivedIndexIdList.</para>
                /// 
                /// <b>Example:</b>
                /// <para>223553</para>
                /// </summary>
                [NameInMap("DomainSummaryId")]
                [Validation(Required=false)]
                public long? DomainSummaryId { get; set; }

            }

        }

        /// <summary>
        /// <para>The HTTP status code of the request. The business success depends on Success and the specific operation result.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <para>The result message of the request. If the request fails, use Code and RequestId to locate the issue.</para>
        /// 
        /// <b>Example:</b>
        /// <para>successful</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>The trace ID of the request. Provide this value when troubleshooting API errors. It cannot be used as a model ID or an asynchronous query credential.</para>
        /// 
        /// <b>Example:</b>
        /// <para>75DD06F8-1661-5A6E-B0A6-7E23133BDC60</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>Indicates whether the request is successful. If the value is false, check Code and Message. If the value is true, read Data.</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
