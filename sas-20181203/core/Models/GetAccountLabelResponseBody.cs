// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class GetAccountLabelResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of labels.</para>
        /// </summary>
        [NameInMap("AccountLabelList")]
        [Validation(Required=false)]
        public List<GetAccountLabelResponseBodyAccountLabelList> AccountLabelList { get; set; }
        public class GetAccountLabelResponseBodyAccountLabelList : TeaModel {
            /// <summary>
            /// <para>The label information.</para>
            /// 
            /// <b>Example:</b>
            /// <para>SasStep</para>
            /// </summary>
            [NameInMap("LabelSeries")]
            [Validation(Required=false)]
            public string LabelSeries { get; set; }

            /// <summary>
            /// <para>The label status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><b>true</b>: Valid.</description></item>
            /// <item><description><b>false</b>: Invalid.</description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>true</para>
            /// </summary>
            [NameInMap("LabelStatus")]
            [Validation(Required=false)]
            public bool? LabelStatus { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7BC55C8F-226E-5AF5-9A2C-2EC43864****</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
