// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.BssOpenApi20171214.Models
{
    public class SetResellerUserStatusRequest : TeaModel {
        /// <summary>
        /// <para>The business type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>FREEZE: User freeze.</description></item>
        /// <item><description>TRUSTEESHIP: User trusteeship.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>FREEZE</para>
        /// </summary>
        [NameInMap("BusinessType")]
        [Validation(Required=false)]
        public string BusinessType { get; set; }

        /// <summary>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public string OwnerId { get; set; }

        /// <summary>
        /// <para>The user status to set. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>Freeze: The frozen status.</description></item>
        /// <item><description>Thaw: The unfrozen status.</description></item>
        /// <item><description>Trusteeship: The trusteeship status.</description></item>
        /// <item><description>TrusteeshipCancel: The non-trusteeship status.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Freeze</para>
        /// </summary>
        [NameInMap("Status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The shutdown mode. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>0: Normal shutdown.</description></item>
        /// <item><description>1: Immediate shutdown.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("StopMode")]
        [Validation(Required=false)]
        public string StopMode { get; set; }

    }

}
