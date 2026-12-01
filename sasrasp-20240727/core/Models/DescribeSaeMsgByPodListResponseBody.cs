// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.SasRasp20240727.Models
{
    public class DescribeSaeMsgByPodListResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of RASP accessed states of the SAE instance pods.</para>
        /// </summary>
        [NameInMap("PodAccessRaspList")]
        [Validation(Required=false)]
        public List<DescribeSaeMsgByPodListResponseBodyPodAccessRaspList> PodAccessRaspList { get; set; }
        public class DescribeSaeMsgByPodListResponseBodyPodAccessRaspList : TeaModel {
            /// <summary>
            /// <para>Indicates whether the pod is integrated with Runtime Application Self-Protection (RASP). Valid values:</para>
            /// <list type="bullet">
            /// <item><description>true: Integrated.</description></item>
            /// <item><description>false: Not integrated.</description></item>
            /// </list>
            /// </summary>
            [NameInMap("AccessRaspState")]
            [Validation(Required=false)]
            public bool? AccessRaspState { get; set; }

            /// <summary>
            /// <para>The pod UID of the SAE instance.</para>
            /// 
            /// <b>Example:</b>
            /// <para>pod-id-test</para>
            /// </summary>
            [NameInMap("PodId")]
            [Validation(Required=false)]
            public string PodId { get; set; }

        }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>DF0B5683-6BD3-5FDC-AC67-774F8414DF0A</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
