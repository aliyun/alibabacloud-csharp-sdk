// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dypnsapi20170525.Models
{
    public class GetMobileRequest : TeaModel {
        /// <summary>
        /// <para>The logon token obtained by the client SDK. The validity period and usage limits of the token are as follows:</para>
        /// <list type="bullet">
        /// <item><description>China Telecom: 10 minutes, can be used only once.</description></item>
        /// <item><description>China Unicom: 30 minutes, can be used only once.</description></item>
        /// <item><description>China Mobile: 2 minutes, can be used only once.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Dfafdafad5422****</para>
        /// </summary>
        [NameInMap("AccessToken")]
        [Validation(Required=false)]
        public string AccessToken { get; set; }

        /// <summary>
        /// <para>The external serial number.</para>
        /// 
        /// <b>Example:</b>
        /// <para>22345****</para>
        /// </summary>
        [NameInMap("OutId")]
        [Validation(Required=false)]
        public string OutId { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

    }

}
