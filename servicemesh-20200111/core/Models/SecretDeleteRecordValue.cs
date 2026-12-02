// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class SecretDeleteRecordValue : TeaModel {
        /// <summary>
        /// <para>The status of the key deletion. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>success</c>: The key was deleted.</para>
        /// </description></item>
        /// <item><description><para><c>fail</c>: The deletion failed.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("State")]
        [Validation(Required=false)]
        public string State { get; set; }

        /// <summary>
        /// <para>The cluster ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>BD65C0AD-D3C6-48D3-8D93-38D2015C****</para>
        /// </summary>
        [NameInMap("ClusterId")]
        [Validation(Required=false)]
        public string ClusterId { get; set; }

        /// <summary>
        /// <para>The error message that is returned if an error occurs. This parameter is empty if the operation is successful.</para>
        /// 
        /// <b>Example:</b>
        /// <para>timeout</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

    }

}
