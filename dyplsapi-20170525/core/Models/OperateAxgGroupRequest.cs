// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dyplsapi20170525.Models
{
    public class OperateAxgGroupRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the G group in AXG, which is the GID.</para>
        /// <para>You can view the GID by using one of the following methods:</para>
        /// <list type="bullet">
        /// <item><description>To view the GID, log on to the Phone Number Privacy Protection console, go to the <a href="https://dyplsnext.console.aliyun.com/number-pool">Number Pool Management</a> page, filter for <b>AXG Private Number</b>, and then click <b>G Number Group Management</b> to view the GIDs of all G number groups.</description></item>
        /// <item><description>If the G number group was created by calling the <a href="https://help.aliyun.com/document_detail/110250.html">CreateAxgGroup</a> operation, the <b>GroupID</b> response parameter of the operation is the <b>GroupID</b> request parameter here.</description></item>
        /// </list>
        /// <remarks>
        /// <para>A G number group must contain at least one phone number.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200001234****</para>
        /// </summary>
        [NameInMap("GroupId")]
        [Validation(Required=false)]
        public long? GroupId { get; set; }

        /// <summary>
        /// <para>The phone numbers to be operated on.</para>
        /// <para>Separate multiple phone numbers with commas (,). You can specify up to 200 phone numbers at a time.</para>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>If you set the <b>OperateType</b> parameter to <b>addNumbers</b>, the phone numbers specified by the <b>Numbers</b> parameter are <b>added</b> to the G number group.</description></item>
        /// <item><description>If you set the <b>OperateType</b> parameter to <b>deleteNumbers</b>, the phone numbers specified by the <b>Numbers</b> parameter are <b>deleted</b> from the G number group.</description></item>
        /// <item><description>If you set the <b>OperateType</b> parameter to <b>overwriteNumbers</b>, the existing phone numbers in the G number group are <b>fully replaced</b> with the phone numbers specified by the <b>Numbers</b> parameter.</description></item>
        /// </list>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1390000****,1380000****</para>
        /// </summary>
        [NameInMap("Numbers")]
        [Validation(Required=false)]
        public string Numbers { get; set; }

        /// <summary>
        /// <para>The type of operation to perform on the G number group. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>addNumbers</b>: adds phone numbers.</description></item>
        /// <item><description><b>deleteNumbers</b>: deletes phone numbers.</description></item>
        /// <item><description><b>overwriteNumbers</b>: fully replaces phone numbers. All existing phone numbers in the G number group are deleted and new phone numbers are added.</description></item>
        /// </list>
        /// <remarks>
        /// <list type="bullet">
        /// <item><description>You can add up to 200 phone numbers at a time.</description></item>
        /// <item><description>When you fully replace phone numbers, the G number group can contain a maximum of 200 existing phone numbers.</description></item>
        /// </list>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>addNumbers</para>
        /// </summary>
        [NameInMap("OperateType")]
        [Validation(Required=false)]
        public string OperateType { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The key of the number pool.</para>
        /// <para>You can obtain the <b>number pool key</b> on the <a href="https://dyplsnext.console.aliyun.com/number-pool">Number Pool Management</a> page in the Phone Number Privacy Protection console.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>FC10000012345****</para>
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

    }

}
