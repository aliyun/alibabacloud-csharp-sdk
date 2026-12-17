// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class SearchMediaWorkflowRequest : TeaModel {
        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        /// <summary>
        /// <para>The page number. Default value: <b>1</b>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public long? PageNumber { get; set; }

        /// <summary>
        /// <para>The number of entries to return on each page.</para>
        /// <list type="bullet">
        /// <item><description><para>Maximum value: <b>100</b>.</para>
        /// </description></item>
        /// <item><description><para>Default value: <b>10</b>.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public long? PageSize { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The list of media workflow states. You can specify multiple states and separate them with commas (,). Default value: <b>Inactive,Active,Deleted</b>, which indicates all states. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para><b>Inactive</b>: Inactive.</para>
        /// </description></item>
        /// <item><description><para><b>Active</b>: Active.</para>
        /// </description></item>
        /// <item><description><para><b>Deleted</b>: Deleted.</para>
        /// </description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>Inactive,Active,Deleted</para>
        /// </summary>
        [NameInMap("StateList")]
        [Validation(Required=false)]
        public string StateList { get; set; }

    }

}
