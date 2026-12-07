// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ons20190214.Models
{
    public class OnsInstanceUpdateRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the instance whose name or description you want to update.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>MQ_INST_188077086902****_BXSuW61e</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The updated name of the instance. The name must meet the following requirements:</para>
        /// <list type="bullet">
        /// <item><description><para>The instance name must be unique in the region where the instance is deployed.</para>
        /// </description></item>
        /// <item><description><para>The name must be 3 to 64 characters in length and can contain Chinese characters, letters, digits, hyphens (-), and underscores (_).</para>
        /// </description></item>
        /// <item><description><para>If you leave this parameter empty, the name is not updated.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>名字更新</para>
        /// </summary>
        [NameInMap("InstanceName")]
        [Validation(Required=false)]
        public string InstanceName { get; set; }

        /// <summary>
        /// <para>The updated description of the instance. If you leave this parameter empty, the description is not updated.</para>
        /// 
        /// <b>Example:</b>
        /// <para>备注更新</para>
        /// </summary>
        [NameInMap("Remark")]
        [Validation(Required=false)]
        public string Remark { get; set; }

    }

}
