// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Servicemesh20200111.Models
{
    public class DescribeUsersWithPermissionsRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to list the IDs of RAM users or RAM roles. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><c>SubUser</c>: Lists the IDs of RAM users.</para>
        /// </description></item>
        /// <item><description><para><c>RamRole</c>: Lists the IDs of RAM roles.</para>
        /// </description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>SubUser</para>
        /// </summary>
        [NameInMap("UserType")]
        [Validation(Required=false)]
        public string UserType { get; set; }

    }

}
