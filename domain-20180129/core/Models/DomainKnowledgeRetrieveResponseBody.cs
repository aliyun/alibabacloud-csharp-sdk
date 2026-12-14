// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Domain20180129.Models
{
    public class DomainKnowledgeRetrieveResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of retrieve result.</para>
        /// </summary>
        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<DomainKnowledgeRetrieveResponseBodyData> Data { get; set; }
        public class DomainKnowledgeRetrieveResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The score of the retrieved text. A higher score indicates a more relevant result.</para>
            /// 
            /// <b>Example:</b>
            /// <para>0.6</para>
            /// </summary>
            [NameInMap("Score")]
            [Validation(Required=false)]
            public double? Score { get; set; }

            /// <summary>
            /// <para>Source of retrieve results.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Domestic Business Knowledge Base</para>
            /// </summary>
            [NameInMap("Source")]
            [Validation(Required=false)]
            public string Source { get; set; }

            /// <summary>
            /// <para>Retrieved text.</para>
            /// 
            /// <b>Example:</b>
            /// <para>On Alibaba Cloud&quot;s domestic website, domain name renewal can be done through the following methods.</para>
            /// </summary>
            [NameInMap("Text")]
            [Validation(Required=false)]
            public string Text { get; set; }

        }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>019FABCB-6C7D-18FE-AA42-922BFC9555D9</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
