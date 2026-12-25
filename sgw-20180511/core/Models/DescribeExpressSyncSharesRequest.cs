// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sgw20180511.Models
{
    public class DescribeExpressSyncSharesRequest : TeaModel {
        /// <summary>
        /// <para>A list of express synchronization group IDs. The IDs are separated by commas.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sync-0002xetjdlxne2sd***,sync-0004agfrbke1l39p***</para>
        /// </summary>
        [NameInMap("ExpressSyncIds")]
        [Validation(Required=false)]
        public string ExpressSyncIds { get; set; }

        /// <summary>
        /// <para>Specifies whether to query the shares that have been added to the express synchronization group. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: queries the information about shares that can be added to the express synchronization group.</description></item>
        /// <item><description>false: queries the information about shares that are in the express synchronization group.</description></item>
        /// </list>
        /// <para>Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("IsExternal")]
        [Validation(Required=false)]
        public bool? IsExternal { get; set; }

        [NameInMap("SecurityToken")]
        [Validation(Required=false)]
        public string SecurityToken { get; set; }

    }

}
