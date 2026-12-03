// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dypnsapi20170525.Models
{
    public class QueryGateVerifyBillingPublicRequest : TeaModel {
        /// <summary>
        /// <para>The authentication method. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>0</b>: Local phone number verification.</para>
        /// </description></item>
        /// <item><description><para><b>1</b>: One-click logon.</para>
        /// </description></item>
        /// <item><description><para><b>2</b>: All.</para>
        /// </description></item>
        /// <item><description><para><b>3</b>: Liveness verification.</para>
        /// </description></item>
        /// <item><description><para><b>4</b>: SMS verification.</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("AuthenticationType")]
        [Validation(Required=false)]
        public int? AuthenticationType { get; set; }

        /// <summary>
        /// <para>The billing month. The format is YYYYMM. Example: 202111.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>202111</para>
        /// </summary>
        [NameInMap("Month")]
        [Validation(Required=false)]
        public string Month { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

    }

}
