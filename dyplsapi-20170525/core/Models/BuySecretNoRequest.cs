// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dyplsapi20170525.Models
{
    public class BuySecretNoRequest : TeaModel {
        /// <summary>
        /// <para>The location of the phone number.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>Currently, only locations in the Chinese mainland are supported.</description></item>
        /// <item><description>95 numbers are not region-specific. If you purchase a 95 number, set this parameter to <b>Nationwide</b>.</description></item>
        /// </list>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Hangzhou</para>
        /// </summary>
        [NameInMap("City")]
        [Validation(Required=false)]
        public string City { get; set; }

        /// <summary>
        /// <para>Specifies whether to place the phone number in the display number pool.</para>
        /// <remarks>
        /// <para>This parameter takes effect only for customers who have enabled the number display feature.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("DisplayPool")]
        [Validation(Required=false)]
        public bool? DisplayPool { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The key of the number pool. Logon to the <a href="https://dypls.console.aliyun.com/dypls.htm#/account">Phone Number Privacy Protection console</a> and view the number pool key in the <b>Number Pool Management</b> section.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>FC123456</para>
        /// </summary>
        [NameInMap("PoolKey")]
        [Validation(Required=false)]
        public string PoolKey { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The prefix of the phone number. When you purchase a phone number, if you specify <b>SecretNo</b>, the system performs a fuzzy match on phone numbers based on the specified prefix.</para>
        /// <remarks>
        /// <para>You can specify a prefix of up to 18 digits.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>130</para>
        /// </summary>
        [NameInMap("SecretNo")]
        [Validation(Required=false)]
        public string SecretNo { get; set; }

        /// <summary>
        /// <para>The type of the phone number. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>1</b>: virtual operator number, such as 170 or 171.</description></item>
        /// <item><description><b>2</b>: carrier number.</description></item>
        /// <item><description><b>3</b>: 95 number.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("SpecId")]
        [Validation(Required=false)]
        public long? SpecId { get; set; }

    }

}
