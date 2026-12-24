// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Clickhouse20230522.Models
{
    public class ModifyLangfuseLoginSettingsRequest : TeaModel {
        /// <summary>
        /// <para>The Langfuse instance ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>lfs-bp1*****</para>
        /// </summary>
        [NameInMap("DBInstanceId")]
        [Validation(Required=false)]
        public string DBInstanceId { get; set; }

        /// <summary>
        /// <para>Specifies whether to disable registration through the Langfuse UI. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Registration is disabled.</description></item>
        /// <item><description>false: Registration is allowed.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("DisableSignup")]
        [Validation(Required=false)]
        public bool? DisableSignup { get; set; }

        /// <summary>
        /// <para>Specifies whether to disable username and password logon. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: Username and password logon is disabled.</description></item>
        /// <item><description>false: Username and password logon is allowed.
        /// If username and password logon is disabled, users can log on only through SSO.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("DisableUsernamePassword")]
        [Validation(Required=false)]
        public bool? DisableUsernamePassword { get; set; }

        /// <summary>
        /// <para>The type of the logon endpoint. This parameter determines whether the SSO callback base URL uses a public endpoint or a VPC internal endpoint. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>public: public network.</description></item>
        /// <item><description>vpc: VPC internal network.
        /// The value is case-insensitive.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>public</para>
        /// </summary>
        [NameInMap("LoginEndpointType")]
        [Validation(Required=false)]
        public string LoginEndpointType { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

    }

}
