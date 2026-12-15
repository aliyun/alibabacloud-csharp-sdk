// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class UpdateMachineGroupRequest : TeaModel {
        /// <summary>
        /// <para>The attributes of the machine group. Default value: empty.</para>
        /// </summary>
        [NameInMap("groupAttribute")]
        [Validation(Required=false)]
        public UpdateMachineGroupRequestGroupAttribute GroupAttribute { get; set; }
        public class UpdateMachineGroupRequestGroupAttribute : TeaModel {
            /// <summary>
            /// <para>The identifier of the external management system on which the machine group depends. Default value: empty.</para>
            /// 
            /// <b>Example:</b>
            /// <para>testgroup2</para>
            /// </summary>
            [NameInMap("externalName")]
            [Validation(Required=false)]
            public string ExternalName { get; set; }

            /// <summary>
            /// <para>The topic of the machine group. Default value: empty.</para>
            /// 
            /// <b>Example:</b>
            /// <para>testtopic2</para>
            /// </summary>
            [NameInMap("groupTopic")]
            [Validation(Required=false)]
            public string GroupTopic { get; set; }

        }

        /// <summary>
        /// <para>The name of the machine group.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test-machine-group</para>
        /// </summary>
        [NameInMap("groupName")]
        [Validation(Required=false)]
        public string GroupName { get; set; }

        /// <summary>
        /// <para>The type of the machine group. Set the value to an empty string.</para>
        /// 
        /// <b>Example:</b>
        /// <para>&quot;&quot;</para>
        /// </summary>
        [NameInMap("groupType")]
        [Validation(Required=false)]
        public string GroupType { get; set; }

        /// <summary>
        /// <para>The identifier type of the machine group. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>ip: IP-based machine group.</description></item>
        /// <item><description>userdefined: custom identifier-based machine group.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>userdefined</para>
        /// </summary>
        [NameInMap("machineIdentifyType")]
        [Validation(Required=false)]
        public string MachineIdentifyType { get; set; }

        /// <summary>
        /// <para>The identifier information of the machine group.</para>
        /// <list type="bullet">
        /// <item><description>If machineIdentifyType is set to ip, specify the IP addresses of the servers.</description></item>
        /// <item><description>If machineIdentifyType is set to userdefined, specify the custom identifiers.</description></item>
        /// </list>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;uu_id_1&quot;,&quot;uu_id_2&quot;]</para>
        /// </summary>
        [NameInMap("machineList")]
        [Validation(Required=false)]
        public List<string> MachineList { get; set; }

    }

}
