// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hbr20170908.Models
{
    public class AddCrossAccountRequest : TeaModel {
        /// <summary>
        /// <para>The alias, which can be up to 32 characters in length. This parameter is not required when cross-account backup is configured based on a resource directory.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Source account 1</para>
        /// </summary>
        [NameInMap("Alias")]
        [Validation(Required=false)]
        public string Alias { get; set; }

        /// <summary>
        /// <para>The name of the RAM role of the account to be backed up when cross-account backup is configured based on RAM role assumption.</para>
        /// 
        /// <b>Example:</b>
        /// <para>hbrcrossrole</para>
        /// </summary>
        [NameInMap("CrossAccountRoleName")]
        [Validation(Required=false)]
        public string CrossAccountRoleName { get; set; }

        /// <summary>
        /// <para>The cross-account backup type. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>CROSS_ACCOUNT</b>: Cross-account backup based on RAM role assumption.</description></item>
        /// <item><description><b>CROSS_ACCOUNT_BY_RD</b>: Cross-account backup based on a resource directory.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>CROSS_ACCOUNT</para>
        /// </summary>
        [NameInMap("CrossAccountType")]
        [Validation(Required=false)]
        public string CrossAccountType { get; set; }

        /// <summary>
        /// <para>The UID of the account to be backed up.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1589753xxxxxx625</para>
        /// </summary>
        [NameInMap("CrossAccountUserId")]
        [Validation(Required=false)]
        public long? CrossAccountUserId { get; set; }

    }

}
