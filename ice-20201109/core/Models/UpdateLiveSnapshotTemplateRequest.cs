// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.ICE20201109.Models
{
    public class UpdateLiveSnapshotTemplateRequest : TeaModel {
        /// <summary>
        /// <para>The file format for overwrite snapshots.</para>
        /// <list type="bullet">
        /// <item><description>It cannot start with a forward slash (/) and currently supports only the .jpg extension.</description></item>
        /// <item><description>The maximum length is 255 characters.</description></item>
        /// <item><description>Supported placeholder: {JobId}, which indicates the snapshot job ID.</description></item>
        /// <item><description>Placeholders such as {UnixTimestamp}, {Sequence}, and {Date} are not allowed.</description></item>
        /// <item><description>You must specify at least one of the file formats for overwrite snapshots and sequence snapshots.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>snapshot/{JobId}.jpg</para>
        /// </summary>
        [NameInMap("OverwriteFormat")]
        [Validation(Required=false)]
        public string OverwriteFormat { get; set; }

        /// <summary>
        /// <para>The file format for sequence snapshots.</para>
        /// <list type="bullet">
        /// <item><description>It cannot start with a forward slash (/) and currently supports only the .jpg extension.</description></item>
        /// <item><description>The maximum length is 255 characters.</description></item>
        /// <item><description>Supported placeholders: {JobId} (snapshot job ID), {Date} (snapshot date), {UnixTimestamp} (timestamp), and {Sequence} (sequence number). You must specify at least one of {UnixTimestamp} and {Sequence}.</description></item>
        /// <item><description>You must specify at least one of the file formats for overwrite snapshots and sequence snapshots.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>snapshot/{JobId}/{UnixTimestamp}.jpg</para>
        /// </summary>
        [NameInMap("SequenceFormat")]
        [Validation(Required=false)]
        public string SequenceFormat { get; set; }

        /// <summary>
        /// <para>The template ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para><b><b>a046-263c-3560-978a-fb287782</b></b></para>
        /// </summary>
        [NameInMap("TemplateId")]
        [Validation(Required=false)]
        public string TemplateId { get; set; }

        /// <summary>
        /// <para>The template name. The maximum length is 128 characters.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>template1</para>
        /// </summary>
        [NameInMap("TemplateName")]
        [Validation(Required=false)]
        public string TemplateName { get; set; }

        /// <summary>
        /// <para>The time interval between snapshots, in seconds. Valid values: 5 to 3600.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>5</para>
        /// </summary>
        [NameInMap("TimeInterval")]
        [Validation(Required=false)]
        public int? TimeInterval { get; set; }

    }

}
