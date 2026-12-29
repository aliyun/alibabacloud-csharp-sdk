// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Pai_dlc20201203.Models
{
    public class TokenSettings : TeaModel {
        /// <summary>
        /// <para>Specifies whether to allow cross-account access by using a shared link.</para>
        /// </summary>
        [NameInMap("EnableCrossAccountAccess")]
        [Validation(Required=false)]
        public bool? EnableCrossAccountAccess { get; set; }

        /// <summary>
        /// <para>Specifies whether to allow downloading task logs by using a shared link.</para>
        /// </summary>
        [NameInMap("EnableLogDownloadJob")]
        [Validation(Required=false)]
        public bool? EnableLogDownloadJob { get; set; }

        /// <summary>
        /// <para>Specifies the purpose of the token. This parameter takes effect only when TargetType is set to tensorboard. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Share: Used to share TensorBoard task information. It allows querying TensorBoard task details but does not allow access to the TensorBoard page. This is the default value.</description></item>
        /// <item><description>Access: Used to log on to and access the TensorBoard page. The token can be used for logon within 15 minutes after it is issued, and the access validity period is 24 hours after issuance.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Access</para>
        /// </summary>
        [NameInMap("ShareType")]
        [Validation(Required=false)]
        public string ShareType { get; set; }

    }

}
