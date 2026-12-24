// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class DeleteAttackPathSensitiveAssetConfigRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the attack path sensitive asset setting.</para>
        /// <remarks>
        /// <para>You can call the <a href="~~GetAttackPathSensitiveAssetConfig~~">GetAttackPathSensitiveAssetConfig</a> operation with ConfigType set to asset_instance to query configured sensitive asset settings and obtain this ID.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>apsac-123</para>
        /// </summary>
        [NameInMap("AttackPathSensitiveAssetConfigId")]
        [Validation(Required=false)]
        public string AttackPathSensitiveAssetConfigId { get; set; }

        /// <summary>
        /// <para>The ID of the member accounts in the resource directory (folder) (Alibaba Cloud account).</para>
        /// <remarks>
        /// <para>You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

    }

}
