// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class SecretCreateRecordValue : TeaModel {
        /// <summary>
        /// <para>The state of the gateway secret creation. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>success</c>: The creation is successful.</para>
        /// </description></item>
        /// <item><description><para><c>fail</c>: The creation failed.</para>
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
        /// <para>The ID of the data plane cluster.</para>
        /// 
        /// <b>Example:</b>
        /// <para>c08ba3fd1e6484b0f8cc1ad8xe10d****</para>
        /// </summary>
        [NameInMap("ClusterId")]
        [Validation(Required=false)]
        public string ClusterId { get; set; }

        /// <summary>
        /// <para>If an error occurs, an error message is returned. If the operation is successful, this parameter is empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>timeout</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

    }

}
